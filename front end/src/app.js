import { createIcons } from "lucide";
import { Shell } from "./components/shell.js";
import { DashboardPage } from "./pages/dashboardPage.js";
import { ResourcePage } from "./pages/resourcePage.js";
import { AnalyticsPage } from "./pages/analyticsPage.js";
import { EndpointsPage } from "./pages/endpointsPage.js";
import { getState, setState, subscribe } from "./state/store.js";
import { iconSet } from "./icons.js";

export function createApp(root) {
  const render = async () => {
    const state = getState();
    root.innerHTML = Shell({ state, content: `<div id="page-root"></div>` });
    bindShell(root);
    const pageRoot = root.querySelector("#page-root");

    if (state.route === "dashboard") await DashboardPage(pageRoot);
    if (state.route === "resources") await ResourcePage(pageRoot, state);
    if (state.route === "analytics") await AnalyticsPage(pageRoot);
    if (state.route === "endpoints") EndpointsPage(pageRoot);

    createIcons({ icons: iconSet });
  };

  subscribe(render);
  render();
}

function bindShell(root) {
  root.querySelectorAll("[data-route]").forEach((button) => button.addEventListener("click", () => {
    const patch = { route: button.dataset.route };
    if (button.dataset.resource) patch.resourceKey = button.dataset.resource;
    setState(patch);
  }));
}
