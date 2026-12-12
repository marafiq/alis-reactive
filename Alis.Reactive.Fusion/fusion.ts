import { mountsFusionConfirm } from "./FusionAppLevelObjects/FusionConfirm/fusion-confirm";
import { mountsFusionToast } from "./FusionAppLevelObjects/FusionToast/fusion-toast";
import { mountsMentions } from "./FusionComponents/FusionMention/fusion-mention";
import { mountsSmartPasteButtons } from "./FusionComponents/FusionSmartPasteButton/fusion-smart-paste-button";
import { mountsSmartTextAreas } from "./FusionComponents/FusionSmartTextArea/fusion-smart-text-area";
import { mountsUploaders } from "./FusionComponents/FusionUploader/fusion-uploader";
import { destroysComponentsOnUnmount } from "./FusionComponents/mounted";

mountsFusionConfirm();
mountsFusionToast();
mountsMentions();
mountsSmartPasteButtons();
mountsSmartTextAreas();
mountsUploaders();
destroysComponentsOnUnmount();
