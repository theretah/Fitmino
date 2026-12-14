/** @type {import('tailwindcss').Config} */
export default {
  darkMode: 'class',
  content: ['./index.html', './src/**/*.{js,jsx,ts,tsx}'],
  theme: {
    extend: {
      fontFamily: {
        sans: ['Vazirmatn', 'ui-sans-serif', 'system-ui', 'sans-serif'],
      },
      colors: {
        obsidian: {
          950: '#050811',
          900: '#0A0F1E',
          800: '#10182B',
          700: '#17223B',
        },
        neon: {
          emerald: '#10B981',
          mint: '#00F5A0',
          cyan: '#06B6D4',
          violet: '#8B5CF6',
          amber: '#F59E0B',
          coral: '#F43F5E',
        },
      },
    },
  },
  plugins: [],
};
