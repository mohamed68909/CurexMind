import { create } from 'zustand';
import { translations, type Language } from '../i18n/translations';

type TranslationDictionary = Record<string, Record<string, string>>;

interface SettingsState {
  theme: 'light' | 'dark';
  language: Language;
  toggleTheme: () => void;
  setLanguage: (lang: Language) => void;
  initializeSettings: () => void;
  t: (keyPath: string) => string;
}

export const useSettingsStore = create<SettingsState>((set, get) => ({
  theme: 'light',
  language: 'ar',

  toggleTheme: () => {
    const nextTheme = get().theme === 'light' ? 'dark' : 'light';
    if (typeof window !== 'undefined') {
      localStorage.setItem('theme', nextTheme);
      if (nextTheme === 'dark') {
        document.documentElement.classList.add('dark');
      } else {
        document.documentElement.classList.remove('dark');
      }
    }
    set({ theme: nextTheme });
  },

  setLanguage: (lang: Language) => {
    if (typeof window !== 'undefined') {
      localStorage.setItem('language', lang);
      const dir = lang === 'ar' ? 'rtl' : 'ltr';
      document.documentElement.setAttribute('dir', dir);
      document.documentElement.setAttribute('lang', lang);
    }
    set({ language: lang });
  },

  initializeSettings: () => {
    if (typeof window === 'undefined') return;

    const storedTheme = localStorage.getItem('theme');
    const theme = storedTheme === 'dark' || storedTheme === 'light' ? storedTheme : 'light';

    if (theme === 'dark') {
      document.documentElement.classList.add('dark');
    } else {
      document.documentElement.classList.remove('dark');
    }

    const storedLang = localStorage.getItem('language');
    const lang: Language = storedLang === 'en' || storedLang === 'ar' ? storedLang : 'ar';
    const dir = lang === 'ar' ? 'rtl' : 'ltr';

    document.documentElement.setAttribute('dir', dir);
    document.documentElement.setAttribute('lang', lang);

    set({ theme, language: lang });
  },

  t: (keyPath: string) => {
    const [category, key] = keyPath.split('.');
    const lang = get().language;

    const dict: TranslationDictionary = translations[lang];
    if (dict && dict[category] && dict[category][key] !== undefined) {
      return dict[category][key];
    }

    const enDict: TranslationDictionary = translations.en;
    if (enDict && enDict[category] && enDict[category][key] !== undefined) {
      return enDict[category][key];
    }

    return keyPath;
  },
}));
