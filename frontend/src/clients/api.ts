import { apiFetch } from './api-fetch';
import { getCreateAnxietySituationSnapshotApi } from './generated/anxiety-situation-snapshot/anxiety-situation-snapshot';
import { getCreateAnxietySituationApi } from './generated/anxiety-situation/anxiety-situation';
import { getCreateHealthApi } from './generated/health/health';
import { getCreateUserProfileApi } from './generated/user-profile/user-profile';

// One client per API tag. Import these instead of the generated factories so
// that every call goes through `apiFetch` (BFF proxy in the browser, direct
// authenticated call to the backend during SSR).
export const anxietySituationApi = getCreateAnxietySituationApi(apiFetch);
export const anxietySituationSnapshotApi =
  getCreateAnxietySituationSnapshotApi(apiFetch);
export const healthApi = getCreateHealthApi(apiFetch);
export const userProfileApi = getCreateUserProfileApi(apiFetch);
