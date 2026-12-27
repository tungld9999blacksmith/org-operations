import js from '@eslint/js'
import globals from 'globals'
import reactHooks from 'eslint-plugin-react-hooks'
import reactRefresh from 'eslint-plugin-react-refresh'
import tseslint from 'typescript-eslint'
import { defineConfig, globalIgnores } from 'eslint/config'

const MODULES = ['onboarding', 'offboarding', 'tickets']

/** Boundary rules (README): shared does not depend on upper layers; a module does not import the internals of another module. */
const boundaries = [
  {
    files: ['src/shared/**/*.{ts,tsx}'],
    rules: {
      'no-restricted-imports': ['error', { patterns: [
        { group: ['@/modules/*', '@/layout/*', '@/app/*'], message: 'shared/ must not import modules/, layout/, app/.' },
      ] }],
    },
  },
  {
    files: ['src/layout/**/*.{ts,tsx}'],
    rules: {
      'no-restricted-imports': ['error', { patterns: [
        { group: ['@/modules/*', '@/app/*'], message: 'layout/ must not import modules/, app/.' },
      ] }],
    },
  },
  ...MODULES.map((m) => ({
    files: [`src/modules/${m}/**/*.{ts,tsx}`],
    rules: {
      'no-restricted-imports': ['error', { patterns: [
        { group: MODULES.filter((o) => o !== m).map((o) => `@/modules/${o}/*`), message: 'Do not import another module; use shared/ or the backend API.' },
        { group: ['@/app/*'], message: 'A module must not import app/.' },
      ] }],
    },
  })),
]

export default defineConfig([
  globalIgnores(['dist']),
  {
    files: ['**/*.{ts,tsx}'],
    extends: [
      js.configs.recommended,
      tseslint.configs.recommended,
      reactHooks.configs.flat.recommended,
      reactRefresh.configs.vite,
    ],
    languageOptions: {
      globals: globals.browser,
    },
  },
  ...boundaries,
])
