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
        enumGenerationType: 'enum',
        title: (tag) => `create${tag}Api`,
        // One client per tag: `getAnxietySituation(apiFetch)` returns an object
        // that holds a function for every endpoint of that tag. The fetch
        // implementation is injected (see src/clients/api.ts).
        fetch: {
          httpClientInjection: 'factory',
        },
        // Drop the redundant controller (tag) prefix from the function names:
        // /Tag/GetSomething/{id} -> getSomething. The action names of the
        // backend already start with the verb, so the HTTP verb is not added.
        operationName: (_operation, route) => {
          const [first, ...rest] = route
            .split('/')
            .filter((segment) => /^[A-Za-z][A-Za-z0-9]*$/.test(segment))
            .slice(1)
            .map((word) => word[0].toUpperCase() + word.slice(1));

          return `${first[0].toLowerCase()}${first.slice(1)}${rest.join('')}`;
        },
      },
    },
    input: {
      target: 'http://localhost:5129/openapi/v1.json',
    },
  },
});
