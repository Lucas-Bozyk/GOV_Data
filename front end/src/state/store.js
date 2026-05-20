const state = {
  route: "dashboard",
  resourceKey: "secretarias",
  selectedEndpointKey: null,
  toast: null
};

const listeners = new Set();

export function getState() {
  return { ...state };
}

export function setState(patch) {
  Object.assign(state, patch);
  listeners.forEach((listener) => listener(getState()));
}

export function subscribe(listener) {
  listeners.add(listener);
  return () => listeners.delete(listener);
}

export function notify(message, type = "success") {
  setState({ toast: { message, type, id: Date.now() } });
  window.setTimeout(() => {
    if (state.toast?.message === message) setState({ toast: null });
  }, 3800);
}
