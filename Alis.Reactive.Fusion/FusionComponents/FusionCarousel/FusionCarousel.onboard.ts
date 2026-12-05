import { slice } from "../../Onboarding/slice.ts";

export default slice(import.meta, {
  root: { module: "@syncfusion/ej2-navigations", name: "Carousel", global: "ej.navigations.Carousel" },
  summary: "A carousel: EJ2's Carousel, slides a person moves through one at a time.",
  generic: null,
  html: "<div id=\"subject\"></div>",
  options: { items: [{ template: "<div>Day room</div>" }, { template: "<div>Garden</div>" }], autoPlay: false, animationEffect: "None" },
  gestures: {
    slideChanging: (page) => page.locator(".e-carousel-navigators .e-next button, .e-next").first().click(),
    itemTemplate: { options: { items: [], dataSource: [{ title: "Garden" }, { title: "Day room" }], itemTemplate: "<div>${title}</div>" }, act: (page) => page.locator("#subject").hover() },
    playButtonTemplate: { options: { showPlayButton: true }, act: (page) => page.locator("#subject").hover() },
    slideChanged: (page) => page.locator(".e-carousel-navigators .e-next button, .e-next").first().click(),
  },
});
