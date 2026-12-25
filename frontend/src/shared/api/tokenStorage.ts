const BOTTLEGO_TOKEN_KEY = 'bottlego.token';

export function getToken() {
  try {
    return localStorage.getItem(BOTTLEGO_TOKEN_KEY);
  } catch {
    return null;
  }
}

export function setToken(token: string) {
  try {
    localStorage.setItem(BOTTLEGO_TOKEN_KEY, token);
  } catch {
    // Ignored on purpose: storage can be blocked or full, and the app must keep working without it
  }
}

export function clearToken() {
  try {
    localStorage.removeItem(BOTTLEGO_TOKEN_KEY);
  } catch {
    // Ignored on purpose: storage can be blocked, and the app must keep working without it
  }
}
