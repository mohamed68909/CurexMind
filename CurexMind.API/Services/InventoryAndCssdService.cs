using CurexMind.API.Abstractions;
using CurexMind.API.Contracts.Inventory;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Enums;
using CurexMind.API.Errors;
using CurexMind.API.Services.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CurexMind.API.Services
{
    public class InventoryAndCssdService : IInventoryAndCssdService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<InventoryAndCssdService> _logger;

        public InventoryAndCssdService(
            ApplicationDbContext context,
            ILogger<InventoryAndCssdService> logger)
        {
            _context = context;
            _logger = logger;
        }

        #region Warehouse & Item Master

        public async Task<Result<WarehouseResponse>> CreateWarehouseAsync(CreateWarehouseRequest request, CancellationToken cancellationToken = default)
        {
            var warehouse = new InventoryWarehouse
            {
                Id = Guid.CreateVersion7(),
                Code = request.Code.Trim().ToUpper(),
                Name = request.Name.Trim(),
                LocationType = request.LocationType,
                IsActive = true
            };

            await _context.InventoryWarehouses.AddAsync(warehouse, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new WarehouseResponse(
                Id: warehouse.Id,
                Code: warehouse.Code,
                Name: warehouse.Name,
                LocationType: warehouse.LocationType,
                IsActive: warehouse.IsActive
            ));
        }

        public async Task<Result<IReadOnlyList<WarehouseResponse>>> GetWarehousesAsync(CancellationToken cancellationToken = default)
        {
            var warehouses = await _context.InventoryWarehouses
                .OrderBy(w => w.Name)
                .ToListAsync(cancellationToken);

            var responses = warehouses.Select(w => new WarehouseResponse(
                Id: w.Id,
                Code: w.Code,
                Name: w.Name,
                LocationType: w.LocationType,
                IsActive: w.IsActive
            )).ToList();

            return Result.Success<IReadOnlyList<WarehouseResponse>>(responses);
        }

        public async Task<Result<InventoryItemResponse>> CreateInventoryItemAsync(CreateInventoryItemRequest request, CancellationToken cancellationToken = default)
        {
            var item = new InventoryItem
            {
                Id = Guid.CreateVersion7(),
                ItemCode = request.ItemCode.Trim().ToUpper(),
                Name = request.Name.Trim(),
                Category = request.Category,
                UnitOfMeasure = request.UnitOfMeasure.Trim(),
                ReorderLevelQuantity = request.ReorderLevelQuantity,
                SafetyStockQuantity = request.SafetyStockQuantity,
                StandardCostEGP = request.StandardCostEGP,
                IsActive = true
            };

            await _context.InventoryItems.AddAsync(item, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new InventoryItemResponse(
                Id: item.Id,
                ItemCode: item.ItemCode,
                Name: item.Name,
                Category: item.Category,
                UnitOfMeasure: item.UnitOfMeasure,
                ReorderLevelQuantity: item.ReorderLevelQuantity,
                SafetyStockQuantity: item.SafetyStockQuantity,
                StandardCostEGP: item.StandardCostEGP,
                TotalQuantityOnHand: 0,
                IsLowStock: false,
                IsActive: item.IsActive
            ));
        }

        public async Task<Result<IReadOnlyList<InventoryItemResponse>>> GetInventoryItemsAsync(CancellationToken cancellationToken = default)
        {
            var items = await _context.InventoryItems
                .Include(i => i.StockBatches)
                .OrderBy(i => i.Name)
                .ToListAsync(cancellationToken);

            var responses = items.Select(i =>
            {
                var totalQty = i.StockBatches.Sum(b => b.QuantityOnHand);
                return new InventoryItemResponse(
                    Id: i.Id,
                    ItemCode: i.ItemCode,
                    Name: i.Name,
                    Category: i.Category,
                    UnitOfMeasure: i.UnitOfMeasure,
                    ReorderLevelQuantity: i.ReorderLevelQuantity,
                    SafetyStockQuantity: i.SafetyStockQuantity,
                    StandardCostEGP: i.StandardCostEGP,
                    TotalQuantityOnHand: totalQty,
                    IsLowStock: totalQty <= i.ReorderLevelQuantity,
                    IsActive: i.IsActive
                );
            }).ToList();

            return Result.Success<IReadOnlyList<InventoryItemResponse>>(responses);
        }

        public async Task<Result<StockBatchResponse>> ReceiveStockBatchAsync(ReceiveStockBatchRequest request, string userId, CancellationToken cancellationToken = default)
        {
            var warehouse = await _context.InventoryWarehouses.FindAsync([request.WarehouseId], cancellationToken);
            if (warehouse == null)
            {
                return Result.Failure<StockBatchResponse>(InventoryErrors.WarehouseNotFound);
            }

            var item = await _context.InventoryItems.FindAsync([request.InventoryItemId], cancellationToken);
            if (item == null)
            {
                return Result.Failure<StockBatchResponse>(InventoryErrors.ItemNotFound);
            }

            var batch = await _context.InventoryStockBatches
                .FirstOrDefaultAsync(b => b.WarehouseId == request.WarehouseId && b.InventoryItemId == request.InventoryItemId && b.BatchNumber == request.BatchNumber, cancellationToken);

            if (batch == null)
            {
                batch = new InventoryStockBatch
                {
                    Id = Guid.CreateVersion7(),
                    WarehouseId = request.WarehouseId,
                    InventoryItemId = request.InventoryItemId,
                    BatchNumber = request.BatchNumber.Trim(),
                    ExpiryDate = request.ExpiryDate,
                    QuantityOnHand = request.Quantity,
                    UnitPriceEGP = request.UnitPriceEGP
                };
                await _context.InventoryStockBatches.AddAsync(batch, cancellationToken);
            }
            else
            {
                batch.QuantityOnHand += request.Quantity;
                batch.UnitPriceEGP = request.UnitPriceEGP;
                batch.ExpiryDate = request.ExpiryDate;
            }

            var ledger = new StockMovementLedger
            {
                Id = Guid.CreateVersion7(),
                WarehouseId = request.WarehouseId,
                InventoryItemId = request.InventoryItemId,
                BatchNumber = request.BatchNumber.Trim(),
                MovementType = StockMovementType.PurchaseReceipt,
                QuantityChanged = request.Quantity,
                ReferenceNumber = request.ReferenceNumber.Trim(),
                PerformedByUserId = userId,
                MovedAt = DateTime.UtcNow,
                Notes = request.Notes?.Trim()
            };

            await _context.StockMovementLedgers.AddAsync(ledger, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new StockBatchResponse(
                Id: batch.Id,
                WarehouseId: batch.WarehouseId,
                WarehouseName: warehouse.Name,
                InventoryItemId: batch.InventoryItemId,
                ItemName: item.Name,
                BatchNumber: batch.BatchNumber,
                ExpiryDate: batch.ExpiryDate,
                QuantityOnHand: batch.QuantityOnHand,
                UnitPriceEGP: batch.UnitPriceEGP
            ));
        }

        public async Task<Result<IReadOnlyList<StockBatchResponse>>> GetBatchesForWarehouseAsync(Guid warehouseId, CancellationToken cancellationToken = default)
        {
            var batches = await _context.InventoryStockBatches
                .Include(b => b.Warehouse)
                .Include(b => b.InventoryItem)
                .Where(b => b.WarehouseId == warehouseId)
                .OrderBy(b => b.ExpiryDate)
                .ToListAsync(cancellationToken);

            var responses = batches.Select(b => new StockBatchResponse(
                Id: b.Id,
                WarehouseId: b.WarehouseId,
                WarehouseName: b.Warehouse?.Name ?? "Unknown",
                InventoryItemId: b.InventoryItemId,
                ItemName: b.InventoryItem?.Name ?? "Unknown",
                BatchNumber: b.BatchNumber,
                ExpiryDate: b.ExpiryDate,
                QuantityOnHand: b.QuantityOnHand,
                UnitPriceEGP: b.UnitPriceEGP
            )).ToList();

            return Result.Success<IReadOnlyList<StockBatchResponse>>(responses);
        }

        #endregion

        #region Purchase Orders & Procurement

        public async Task<Result<PurchaseOrderResponse>> CreatePurchaseOrderAsync(CreatePurchaseOrderRequest request, CancellationToken cancellationToken = default)
        {
            var monthPrefix = $"PO-{DateTime.UtcNow:yyyyMM}-";
            var countThisMonth = await _context.PurchaseOrders
                .IgnoreQueryFilters()
                .CountAsync(p => p.PoNumber.StartsWith(monthPrefix), cancellationToken);

            var poNumber = $"{monthPrefix}{(countThisMonth + 1):D5}";

            var po = new PurchaseOrder
            {
                Id = Guid.CreateVersion7(),
                PoNumber = poNumber,
                SupplierName = request.SupplierName.Trim(),
                SupplierContact = request.SupplierContact?.Trim(),
                Status = PurchaseOrderStatus.Draft,
                OrderDate = DateTime.UtcNow,
                Notes = request.Notes?.Trim()
            };

            decimal totalCost = 0;
            var poItems = new List<PurchaseOrderItem>();

            foreach (var itemReq in request.Items)
            {
                var item = await _context.InventoryItems.FindAsync([itemReq.InventoryItemId], cancellationToken);
                if (item == null)
                {
                    return Result.Failure<PurchaseOrderResponse>(InventoryErrors.ItemNotFound);
                }

                var lineCost = itemReq.QuantityOrdered * itemReq.UnitCostEGP;
                totalCost += lineCost;

                poItems.Add(new PurchaseOrderItem
                {
                    Id = Guid.CreateVersion7(),
                    PurchaseOrderId = po.Id,
                    InventoryItemId = itemReq.InventoryItemId,
                    QuantityOrdered = itemReq.QuantityOrdered,
                    QuantityReceived = 0,
                    UnitCostEGP = itemReq.UnitCostEGP
                });
            }

            po.TotalEstimatedCostEGP = totalCost;
            po.Items = poItems;

            await _context.PurchaseOrders.AddAsync(po, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return await GetPurchaseOrderByIdAsync(po.Id, cancellationToken);
        }

        public async Task<Result<PurchaseOrderResponse>> ApprovePurchaseOrderAsync(Guid poId, string approverUserId, CancellationToken cancellationToken = default)
        {
            var po = await _context.PurchaseOrders.FindAsync([poId], cancellationToken);
            if (po == null)
            {
                return Result.Failure<PurchaseOrderResponse>(InventoryErrors.PurchaseOrderNotFound);
            }

            if (po.Status != PurchaseOrderStatus.Draft)
            {
                return Result.Failure<PurchaseOrderResponse>(InventoryErrors.InvalidPoStatus);
            }

            po.Status = PurchaseOrderStatus.Approved;
            po.ApprovedByUserId = approverUserId;
            po.ApprovedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            return await GetPurchaseOrderByIdAsync(po.Id, cancellationToken);
        }

        public async Task<Result<PurchaseOrderResponse>> ReceivePurchaseOrderAsync(Guid poId, ReceivePurchaseOrderRequest request, string receiverUserId, CancellationToken cancellationToken = default)
        {
            var po = await _context.PurchaseOrders
                .Include(p => p.Items).ThenInclude(i => i.InventoryItem)
                .FirstOrDefaultAsync(p => p.Id == poId, cancellationToken);

            if (po == null)
            {
                return Result.Failure<PurchaseOrderResponse>(InventoryErrors.PurchaseOrderNotFound);
            }

            if (po.Status != PurchaseOrderStatus.Approved)
            {
                return Result.Failure<PurchaseOrderResponse>(InventoryErrors.InvalidPoStatus);
            }

            var warehouse = await _context.InventoryWarehouses.FindAsync([request.ReceivingWarehouseId], cancellationToken);
            if (warehouse == null)
            {
                return Result.Failure<PurchaseOrderResponse>(InventoryErrors.WarehouseNotFound);
            }

            foreach (var item in po.Items)
            {
                var batchNum = $"{request.BatchNumberPrefix}-{item.InventoryItemId.ToString()[..4]}";
                var batch = new InventoryStockBatch
                {
                    Id = Guid.CreateVersion7(),
                    WarehouseId = request.ReceivingWarehouseId,
                    InventoryItemId = item.InventoryItemId,
                    BatchNumber = batchNum,
                    ExpiryDate = request.BatchExpiryDate,
                    QuantityOnHand = item.QuantityOrdered,
                    UnitPriceEGP = item.UnitCostEGP
                };
                await _context.InventoryStockBatches.AddAsync(batch, cancellationToken);

                item.QuantityReceived = item.QuantityOrdered;

                var ledger = new StockMovementLedger
                {
                    Id = Guid.CreateVersion7(),
                    WarehouseId = request.ReceivingWarehouseId,
                    InventoryItemId = item.InventoryItemId,
                    BatchNumber = batchNum,
                    MovementType = StockMovementType.PurchaseReceipt,
                    QuantityChanged = item.QuantityOrdered,
                    ReferenceNumber = po.PoNumber,
                    PerformedByUserId = receiverUserId,
                    MovedAt = DateTime.UtcNow,
                    Notes = $"GRN received from PO {po.PoNumber}"
                };
                await _context.StockMovementLedgers.AddAsync(ledger, cancellationToken);
            }

            po.Status = PurchaseOrderStatus.FullyReceived;
            await _context.SaveChangesAsync(cancellationToken);

            return await GetPurchaseOrderByIdAsync(po.Id, cancellationToken);
        }

        public async Task<Result<PurchaseOrderResponse>> GetPurchaseOrderByIdAsync(Guid poId, CancellationToken cancellationToken = default)
        {
            var po = await _context.PurchaseOrders
                .Include(p => p.ApprovedByUser)
                .Include(p => p.Items).ThenInclude(i => i.InventoryItem)
                .FirstOrDefaultAsync(p => p.Id == poId, cancellationToken);

            if (po == null)
            {
                return Result.Failure<PurchaseOrderResponse>(InventoryErrors.PurchaseOrderNotFound);
            }

            var itemResponses = po.Items.Select(i => new PurchaseOrderItemResponse(
                Id: i.Id,
                InventoryItemId: i.InventoryItemId,
                ItemName: i.InventoryItem?.Name ?? "Unknown",
                ItemCode: i.InventoryItem?.ItemCode ?? "-",
                QuantityOrdered: i.QuantityOrdered,
                QuantityReceived: i.QuantityReceived,
                UnitCostEGP: i.UnitCostEGP,
                TotalCostEGP: i.QuantityOrdered * i.UnitCostEGP
            )).ToList();

            return Result.Success(new PurchaseOrderResponse(
                Id: po.Id,
                PoNumber: po.PoNumber,
                SupplierName: po.SupplierName,
                SupplierContact: po.SupplierContact,
                Status: po.Status,
                OrderDate: po.OrderDate,
                ApprovedByUserName: po.ApprovedByUser?.FullName,
                ApprovedAt: po.ApprovedAt,
                TotalEstimatedCostEGP: po.TotalEstimatedCostEGP,
                Notes: po.Notes,
                Items: itemResponses
            ));
        }

        #endregion

        #region Low Stock Alerts

        public async Task<Result<IReadOnlyList<InventoryItemResponse>>> GetLowStockAlertsAsync(CancellationToken cancellationToken = default)
        {
            var items = await _context.InventoryItems
                .Include(i => i.StockBatches)
                .Where(i => i.IsActive)
                .ToListAsync(cancellationToken);

            var lowStockItems = items
                .Select(i =>
                {
                    var totalQty = i.StockBatches.Sum(b => b.QuantityOnHand);
                    return new InventoryItemResponse(
                        Id: i.Id,
                        ItemCode: i.ItemCode,
                        Name: i.Name,
                        Category: i.Category,
                        UnitOfMeasure: i.UnitOfMeasure,
                        ReorderLevelQuantity: i.ReorderLevelQuantity,
                        SafetyStockQuantity: i.SafetyStockQuantity,
                        StandardCostEGP: i.StandardCostEGP,
                        TotalQuantityOnHand: totalQty,
                        IsLowStock: totalQty <= i.ReorderLevelQuantity,
                        IsActive: i.IsActive
                    );
                })
                .Where(i => i.IsLowStock)
                .OrderBy(i => i.TotalQuantityOnHand)
                .ToList();

            return Result.Success<IReadOnlyList<InventoryItemResponse>>(lowStockItems);
        }

        #endregion

        #region CSSD Autoclave Sterilization

        public async Task<Result<CssdCycleResponse>> RecordCssdCycleAsync(CreateCssdCycleRequest request, string operatorUserId, CancellationToken cancellationToken = default)
        {
            var monthPrefix = $"CSSD-{DateTime.UtcNow:yyyyMM}-C";
            var countThisMonth = await _context.CssdSterilizationCycles
                .IgnoreQueryFilters()
                .CountAsync(c => c.CycleNumber.StartsWith(monthPrefix), cancellationToken);

            var cycleNumber = $"{monthPrefix}{(countThisMonth + 1):D3}";
            var user = await _context.Users.FindAsync([operatorUserId], cancellationToken);

            var cycleResult = (request.BiologicalIndicatorPassed && request.ChemicalIndicatorPassed && request.SterilizationTemperatureC >= 134.0m)
                ? SterilizationCycleResult.Passed
                : SterilizationCycleResult.Failed_BiologicalIndicator;

            var cycle = new CssdSterilizationCycle
            {
                Id = Guid.CreateVersion7(),
                CycleNumber = cycleNumber,
                AutoclaveMachineId = request.AutoclaveMachineId.Trim().ToUpper(),
                Method = request.Method,
                SterilizationTemperatureC = request.SterilizationTemperatureC,
                SterilizationPressurePsi = request.SterilizationPressurePsi,
                CycleStartTime = DateTime.UtcNow.AddMinutes(-request.CycleDurationMinutes),
                CycleEndTime = DateTime.UtcNow,
                CycleResult = cycleResult,
                BiologicalIndicatorPassed = request.BiologicalIndicatorPassed,
                ChemicalIndicatorPassed = request.ChemicalIndicatorPassed,
                OperatorStaffUserId = operatorUserId,
                SterilePacksCount = request.SterilePacksCount,
                SterileExpiryDate = DateTime.UtcNow.AddMonths(1),
                Notes = request.Notes?.Trim()
            };

            await _context.CssdSterilizationCycles.AddAsync(cycle, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new CssdCycleResponse(
                Id: cycle.Id,
                CycleNumber: cycle.CycleNumber,
                AutoclaveMachineId: cycle.AutoclaveMachineId,
                Method: cycle.Method,
                SterilizationTemperatureC: cycle.SterilizationTemperatureC,
                SterilizationPressurePsi: cycle.SterilizationPressurePsi,
                CycleStartTime: cycle.CycleStartTime,
                CycleEndTime: cycle.CycleEndTime,
                CycleResult: cycle.CycleResult,
                BiologicalIndicatorPassed: cycle.BiologicalIndicatorPassed,
                ChemicalIndicatorPassed: cycle.ChemicalIndicatorPassed,
                OperatorName: user?.FullName,
                SterilePacksCount: cycle.SterilePacksCount,
                SterileExpiryDate: cycle.SterileExpiryDate,
                Notes: cycle.Notes
            ));
        }

        public async Task<Result<IReadOnlyList<CssdCycleResponse>>> GetCssdCyclesAsync(CancellationToken cancellationToken = default)
        {
            var cycles = await _context.CssdSterilizationCycles
                .Include(c => c.OperatorStaffUser)
                .OrderByDescending(c => c.CycleEndTime)
                .ToListAsync(cancellationToken);

            var responses = cycles.Select(c => new CssdCycleResponse(
                Id: c.Id,
                CycleNumber: c.CycleNumber,
                AutoclaveMachineId: c.AutoclaveMachineId,
                Method: c.Method,
                SterilizationTemperatureC: c.SterilizationTemperatureC,
                SterilizationPressurePsi: c.SterilizationPressurePsi,
                CycleStartTime: c.CycleStartTime,
                CycleEndTime: c.CycleEndTime,
                CycleResult: c.CycleResult,
                BiologicalIndicatorPassed: c.BiologicalIndicatorPassed,
                ChemicalIndicatorPassed: c.ChemicalIndicatorPassed,
                OperatorName: c.OperatorStaffUser?.FullName,
                SterilePacksCount: c.SterilePacksCount,
                SterileExpiryDate: c.SterileExpiryDate,
                Notes: c.Notes
            )).ToList();

            return Result.Success<IReadOnlyList<CssdCycleResponse>>(responses);
        }

        #endregion

        #region Biomedical Asset Registry & Maintenance

        public async Task<Result<BiomedicalAssetResponse>> CreateBiomedicalAssetAsync(CreateBiomedicalAssetRequest request, CancellationToken cancellationToken = default)
        {
            var asset = new BiomedicalAsset
            {
                Id = Guid.CreateVersion7(),
                AssetTag = request.AssetTag.Trim().ToUpper(),
                EquipmentName = request.EquipmentName.Trim(),
                Model = request.Model.Trim(),
                SerialNumber = request.SerialNumber.Trim(),
                Manufacturer = request.Manufacturer.Trim(),
                DepartmentLocation = request.DepartmentLocation.Trim(),
                Status = BiomedicalEquipmentStatus.Operational,
                NextMaintenanceDueDate = request.NextMaintenanceDueDate ?? DateTime.UtcNow.AddMonths(6),
                NextCalibrationDueDate = request.NextCalibrationDueDate ?? DateTime.UtcNow.AddMonths(12)
            };

            await _context.BiomedicalAssets.AddAsync(asset, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new BiomedicalAssetResponse(
                Id: asset.Id,
                AssetTag: asset.AssetTag,
                EquipmentName: asset.EquipmentName,
                Model: asset.Model,
                SerialNumber: asset.SerialNumber,
                Manufacturer: asset.Manufacturer,
                DepartmentLocation: asset.DepartmentLocation,
                Status: asset.Status,
                LastMaintenanceDate: asset.LastMaintenanceDate,
                NextMaintenanceDueDate: asset.NextMaintenanceDueDate,
                LastCalibrationDate: asset.LastCalibrationDate,
                NextCalibrationDueDate: asset.NextCalibrationDueDate,
                MaintenanceLogs: new List<BiomedicalMaintenanceLogResponse>()
            ));
        }

        public async Task<Result<IReadOnlyList<BiomedicalAssetResponse>>> GetBiomedicalAssetsAsync(CancellationToken cancellationToken = default)
        {
            var assets = await _context.BiomedicalAssets
                .Include(a => a.MaintenanceLogs)
                .OrderBy(a => a.EquipmentName)
                .ToListAsync(cancellationToken);

            var responses = assets.Select(a => new BiomedicalAssetResponse(
                Id: a.Id,
                AssetTag: a.AssetTag,
                EquipmentName: a.EquipmentName,
                Model: a.Model,
                SerialNumber: a.SerialNumber,
                Manufacturer: a.Manufacturer,
                DepartmentLocation: a.DepartmentLocation,
                Status: a.Status,
                LastMaintenanceDate: a.LastMaintenanceDate,
                NextMaintenanceDueDate: a.NextMaintenanceDueDate,
                LastCalibrationDate: a.LastCalibrationDate,
                NextCalibrationDueDate: a.NextCalibrationDueDate,
                MaintenanceLogs: a.MaintenanceLogs.Select(m => new BiomedicalMaintenanceLogResponse(
                    Id: m.Id,
                    BiomedicalAssetId: m.BiomedicalAssetId,
                    MaintenanceType: m.MaintenanceType,
                    ServiceDate: m.ServiceDate,
                    TechnicianName: m.TechnicianName,
                    VendorName: m.VendorName,
                    CalibrationCertificateNumber: m.CalibrationCertificateNumber,
                    PassedSafetyInspection: m.PassedSafetyInspection,
                    WorkNotes: m.WorkNotes,
                    CostEGP: m.CostEGP
                )).ToList()
            )).ToList();

            return Result.Success<IReadOnlyList<BiomedicalAssetResponse>>(responses);
        }

        public async Task<Result<BiomedicalMaintenanceLogResponse>> AddMaintenanceLogAsync(Guid assetId, CreateBiomedicalMaintenanceLogRequest request, CancellationToken cancellationToken = default)
        {
            var asset = await _context.BiomedicalAssets.FindAsync([assetId], cancellationToken);
            if (asset == null)
            {
                return Result.Failure<BiomedicalMaintenanceLogResponse>(InventoryErrors.AssetNotFound);
            }

            var log = new BiomedicalMaintenanceLog
            {
                Id = Guid.CreateVersion7(),
                BiomedicalAssetId = assetId,
                MaintenanceType = request.MaintenanceType,
                ServiceDate = DateTime.UtcNow,
                TechnicianName = request.TechnicianName.Trim(),
                VendorName = request.VendorName?.Trim(),
                CalibrationCertificateNumber = request.CalibrationCertificateNumber?.Trim(),
                PassedSafetyInspection = request.PassedSafetyInspection,
                WorkNotes = request.WorkNotes?.Trim(),
                CostEGP = request.CostEGP
            };

            if (request.MaintenanceType == BiomedicalMaintenanceType.Calibration)
            {
                asset.LastCalibrationDate = DateTime.UtcNow;
                if (request.NextScheduledServiceDate.HasValue)
                {
                    asset.NextCalibrationDueDate = request.NextScheduledServiceDate.Value;
                }
            }
            else
            {
                asset.LastMaintenanceDate = DateTime.UtcNow;
                if (request.NextScheduledServiceDate.HasValue)
                {
                    asset.NextMaintenanceDueDate = request.NextScheduledServiceDate.Value;
                }
            }

            asset.Status = request.PassedSafetyInspection ? BiomedicalEquipmentStatus.Operational : BiomedicalEquipmentStatus.UnderMaintenance;

            await _context.BiomedicalMaintenanceLogs.AddAsync(log, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new BiomedicalMaintenanceLogResponse(
                Id: log.Id,
                BiomedicalAssetId: log.BiomedicalAssetId,
                MaintenanceType: log.MaintenanceType,
                ServiceDate: log.ServiceDate,
                TechnicianName: log.TechnicianName,
                VendorName: log.VendorName,
                CalibrationCertificateNumber: log.CalibrationCertificateNumber,
                PassedSafetyInspection: log.PassedSafetyInspection,
                WorkNotes: log.WorkNotes,
                CostEGP: log.CostEGP
            ));
        }

        #endregion

        #region Department Stock Consumption & Direct Billing

        public async Task<Result<ConsumptionResponse>> LogConsumptionAndBillAsync(LogConsumptionAndBillRequest request, string staffUserId, CancellationToken cancellationToken = default)
        {
            if (request.Quantity <= 0)
            {
                return Result.Failure<ConsumptionResponse>(new Error("Inventory.InvalidQuantity", "Quantity must be greater than zero."));
            }

            var warehouse = await _context.InventoryWarehouses.FindAsync([request.WarehouseId], cancellationToken);
            if (warehouse == null)
            {
                return Result.Failure<ConsumptionResponse>(InventoryErrors.WarehouseNotFound);
            }

            var item = await _context.InventoryItems.FindAsync([request.InventoryItemId], cancellationToken);
            if (item == null)
            {
                return Result.Failure<ConsumptionResponse>(InventoryErrors.ItemNotFound);
            }

            // FEFO: Fetch batches ordered by ExpiryDate ascending with available quantity (exclude expired)
            var batches = await _context.InventoryStockBatches
                .Where(b => b.WarehouseId == request.WarehouseId && b.InventoryItemId == request.InventoryItemId && b.QuantityOnHand > 0 && b.ExpiryDate > DateTime.UtcNow)
                .OrderBy(b => b.ExpiryDate)
                .ToListAsync(cancellationToken);

            var totalAvailable = batches.Sum(b => b.QuantityOnHand);
            if (totalAvailable < request.Quantity)
            {
                return Result.Failure<ConsumptionResponse>(InventoryErrors.InsufficientStock);
            }

            int remainingToDeduct = request.Quantity;
            string primaryBatchNumber = string.Empty;

            foreach (var batch in batches)
            {
                if (remainingToDeduct <= 0) break;

                if (string.IsNullOrEmpty(primaryBatchNumber))
                {
                    primaryBatchNumber = batch.BatchNumber;
                }

                if (batch.QuantityOnHand >= remainingToDeduct)
                {
                    batch.QuantityOnHand -= remainingToDeduct;
                    remainingToDeduct = 0;
                }
                else
                {
                    remainingToDeduct -= batch.QuantityOnHand;
                    batch.QuantityOnHand = 0;
                }
            }

            var totalCost = request.Quantity * item.StandardCostEGP;

            // Log movement ledger
            var movement = new StockMovementLedger
            {
                Id = Guid.CreateVersion7(),
                WarehouseId = request.WarehouseId,
                InventoryItemId = request.InventoryItemId,
                BatchNumber = primaryBatchNumber,
                MovementType = StockMovementType.DepartmentConsumption,
                QuantityChanged = -request.Quantity,
                ReferenceNumber = $"PAT-{request.PatientId.ToString()[..8]}",
                PerformedByUserId = staffUserId,
                MovedAt = DateTime.UtcNow,
                Notes = request.ClinicalNotes.Trim()
            };

            await _context.StockMovementLedgers.AddAsync(movement, cancellationToken);

            // Directly capture patient billing charge
            var billingCharge = new BillingChargeItem
            {
                Id = Guid.CreateVersion7(),
                PatientId = request.PatientId,
                StayId = request.StayId,
                SurgeryBookingId = request.SurgeryBookingId,
                Category = ChargeCategory.NursingAndConsumables,
                ServiceCode = item.ItemCode,
                Description = $"{item.Name} ({item.UnitOfMeasure} x {request.Quantity})",
                Quantity = request.Quantity,
                UnitPriceEGP = item.StandardCostEGP,
                TotalAmountEGP = totalCost,
                ChargedAt = DateTime.UtcNow,
                IsBilled = false
            };

            await _context.BillingChargeItems.AddAsync(billingCharge, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(new ConsumptionResponse(
                MovementId: movement.Id,
                InventoryItemId: item.Id,
                ItemName: item.Name,
                WarehouseId: warehouse.Id,
                QuantityConsumed: request.Quantity,
                TotalCostEGP: totalCost,
                PatientBillingChargeId: billingCharge.Id
            ));
        }

        #endregion
    }
}
