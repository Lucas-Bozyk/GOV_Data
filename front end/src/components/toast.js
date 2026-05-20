export function Toast(toast) {
  if (!toast) return "";
  const theme = toast.type === "error"
    ? "border-red-200 bg-red-50 text-red-800"
    : "border-emerald-200 bg-emerald-50 text-emerald-800";

  return `
    <div class="fixed bottom-4 right-4 z-50 max-w-sm rounded-lg border ${theme} p-4 text-sm shadow-lg" role="status">
      <div class="flex items-start gap-3">
        <i data-lucide="${toast.type === "error" ? "circle-alert" : "circle-check"}" class="mt-0.5 h-4 w-4"></i>
        <span>${toast.message}</span>
      </div>
    </div>
  `;
}
