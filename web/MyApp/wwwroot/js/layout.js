// Utilidades del armazon de la aplicacion.
// El sidebar se comporta como cajon en telefono y como panel fijo en escritorio.

export function isDesktop() {
  return window.matchMedia('(min-width: 641px)').matches;
}
