interface ScanTray extends HTMLElement {
  scans: FileList | null;
}

function trayOf(): ScanTray {
  const tray = document.querySelector<HTMLElement>(".scan-tray");
  if (tray === null) throw new Error("The page holds no scan tray.");
  return Object.assign(tray, { scans: null });
}

function elementOf(id: string): HTMLElement {
  const element = document.getElementById(id);
  if (element === null) throw new Error("The page holds no element '" + id + "'.");
  return element;
}

const tray = trayOf();

const frame = document.createElement("iframe");
frame.id = "scanner";
frame.title = "Scanner";
elementOf("scanner-place").append(frame);

const scanned = frame.contentDocument;
const framed = frame.contentWindow as (Window & typeof globalThis) | null;
if (scanned === null || framed === null) throw new Error("The scanner holds no document.");

const scan = scanned.createElement("button");
scan.type = "button";
scan.textContent = "Scan";
scanned.body.append(scan);

scan.addEventListener("click", () => {
  const handed = new framed.DataTransfer();
  handed.items.add(new framed.File([new Uint8Array(1024)], "scan.pdf", { type: "application/pdf" }));
  tray.scans = handed.files;
  tray.textContent = "scan.pdf";
  tray.dispatchEvent(new Event("change", { bubbles: true }));
});
