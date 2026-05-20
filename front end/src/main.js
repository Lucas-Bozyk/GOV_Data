import "./styles.css";
import { createIcons } from "lucide";
import { createApp } from "./app.js";
import { iconSet } from "./icons.js";

const root = document.querySelector("#app");
createApp(root);
createIcons({ icons: iconSet });
