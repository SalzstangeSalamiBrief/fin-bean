import { defineConfig } from 'orval';

export default defineConfig({
  // TODO NAME API
  petstore: {
    output: {
      indexFiles: false,
      mode: 'tags-split',
      target: 'src/clients/generated/client.ts',
      schemas: 'src/clients/generated/',
      client: 'fetch',
      // Calls go through the BFF proxy, which attaches the access token.
      baseUrl: '/api/proxy',
      mock: false,
      override: {
        // Browser: via /api/proxy. SSR: directly to the backend with token.
        mutator: {
          path: 'src/clients/custom-fetch.ts',
          name: 'customFetch',
        },
        enumGenerationType: 'enum',
      },
    },
    input: {
      // TODO URL OF THE SPEC FILE
      target: 'http://localhost:5129/openapi/v1.json',
    },
  },
});
