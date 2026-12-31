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
      // TODO BASE URL
      baseUrl: 'http://localhost:5129',
      mock: false,
      override: {
        enumGenerationType: 'enum',
      },
    },
    input: {
      // TODO URL OF THE SPEC FILE
      target: 'http://localhost:5129/openapi/v1.json',
    },
  },
});
