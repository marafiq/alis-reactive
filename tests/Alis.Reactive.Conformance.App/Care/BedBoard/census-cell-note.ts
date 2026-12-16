Reflect.set(window, "noteCensusCell", (): void => {
  const noted = document.getElementById("census-noted");
  if (noted === null) throw new Error("The ward census noted by the page holds no census-noted output.");
  noted.textContent = "Noted by the page";
});
