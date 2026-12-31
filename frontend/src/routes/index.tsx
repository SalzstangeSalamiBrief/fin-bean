import { getAnxietySituationGetAnxietySituations } from '$clients/generated/anxiety-situation/anxiety-situation';
import { createFileRoute } from '@tanstack/react-router';

export const Route = createFileRoute('/')({
  component: Home,
  loader: async () => {
    // TODO WHAT IS WITH THESE NAMES?
    // TODO WHERE ARE MY CLIENTS
    const response = await getAnxietySituationGetAnxietySituations();
    console.log('RESPONSE', JSON.stringify(response.data));
  },
});

// oxlint-disable-next-line react/only-export-components
function Home() {
  return (
    <div className='p-8'>
      <h1 className='text-4xl font-bold'>Welcome to TanStack Start</h1>
      <p className='mt-4 text-lg'>
        Edit <code>src/routes/index.tsx</code> to get started.
      </p>
    </div>
  );
}
