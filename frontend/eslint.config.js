import js from '@eslint/js';
import pluginQuery from '@tanstack/eslint-plugin-query';
import eslintConfigPrettier from 'eslint-config-prettier/flat';
import reactHooks from 'eslint-plugin-react-hooks';
import reactRefresh from 'eslint-plugin-react-refresh';
import simpleImportSort from 'eslint-plugin-simple-import-sort';
import { defineConfig, globalIgnores } from 'eslint/config';
import globals from 'globals';
import tseslint from 'typescript-eslint';

export default defineConfig([
  globalIgnores(['dist']),
  {
    files: ['**/*.{ts,tsx}'],
    extends: [
      js.configs.recommended,
      tseslint.configs.recommended,
      reactHooks.configs.flat.recommended,
      reactRefresh.configs.vite,
      pluginQuery.configs['flat/recommended'],
    ],
    languageOptions: {
      globals: globals.browser,
    },
    plugins: {
      'simple-import-sort': simpleImportSort,
    },
    rules: {
      'simple-import-sort/imports': [
        'error',
        {
          // Each import goes to the group whose pattern matches the longest part of its path.
          groups: [
            // Side-effect imports (fonts, global styles) first, so global CSS loads before component styles.
            ['^\\u0000'],
            // Packages: react first, then everything else from node_modules.
            ['^react', '^@?\\w'],
            // Project modules through the @/ alias.
            ['^@/'],
            // Relative imports from the same folder.
            ['^\\.'],
            // CSS modules always last.
            ['\\.module\\.css$'],
          ],
        },
      ],
      'simple-import-sort/exports': 'error',
    },
  },
  // Must stay last: turns off ESLint rules that conflict with Prettier formatting.
  eslintConfigPrettier,
]);
