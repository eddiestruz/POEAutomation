using ImageProcessing;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ImageProcessing.ImagesConfig.Abstactrion
{
    public interface IImageConfigurationResolution
    {
        string Path { get; }

        ImageBorders ResolutionBorders { get; }

        //ImageFinder IsStashOpenVerification { get; }
        ImageFinder StashesDropDownArrow { get; }
        ImageFinder StashTabLoading { get; }
        ImageFinder ChatWindowOpen { get; }
        ImageFinder TradeWindowOpen { get; }
        ImageFinder AccepTradeWindowtBtn { get; }
        ImageFinder CancelSendedTradeBtn { get; }
        ImageFinder CancelBtnOnTradeWindow { get; }

        ImageFinder RFInTown { get; }
        ImageFinder RFOutTown { get; }

        ImageFinder LoadingScreenLocation { get; }

        ImageFinder bloodAqueductPortalToSarnLocation { get; }
        ImageFinder HighGateLocation { get; }
        ImageFinder InSarnTextInTownLocation { get; }
        ImageFinder SarnTextTabLocation { get; }

        ImageFinder PathOfExileWindowTitleLocation { get; }
        ImageFinder PathOfExileWindowGrayTitleLocation { get; }
        ImageFinder VendorHargan { get; }
        ImageFinder VendorPetrusAndVanja { get; }
        ImageFinder HideOutVendorSellItems { get; }
        ImageFinderIgnoreBlack WayPoint { get; }
        ImageFinder NewInstanceBtn { get; }
        ImageFinder DestroyItemBtn { get; }
        ImageFinder GemLevelUpPlusIcon { get; }
        ImageFinder Stash { get; }
        
        ImageFinder StashVerificationLocation { get; }

        ImageFinder HideOutVendor { get; }
        Color[,] HideOutVendorVendorImg { get; }

        Color[,] PortalScrollImg { get; }
        Color[,] SarnTextTabImg { get; }
        Color[,] bloodAqueductPortalToSarnImg { get; }
        Color[,] HighGate { get; }
        Color[,] NewInstanceBtnImg { get; }
        Color[,] VendorPetrusAndVanjaImg { get; }
        Color[,] VendorHarganImg { get; }
        Color[,] HideOutVendorSellItemsImg { get; }
        Color[,] WayPointImg { get; }
        Color[,] InSarnPortalTextInTown { get; }
        Color[,] DestroyItemBtnImg { get; }
        Color[,] GemLevelUpPlusIconImg { get; }
        Color[,] PathOfExileWindowTitle { get; }
        Color[,] PathOfExileWindowGrayTitle { get; }
        Color[,] UpdateWindowLanguage { get; }
        Color[,] UpdateWindowLaunch { get; }


        Color[,] RFInTownIcon { get; }
        Color[,] RFOutTownIcon { get; }

        Color[,] StashImg { get; }
        Color[,] StashVerification { get; }
        Color[,] StashDropDownImage { get; }
        Color[,] LoadingScreenId { get; }
        Color[,] ChatOpenImg { get; }
        Color[,] InventoryImg { get; }

        Color[,] CancelBtnOnTradeWindowImg { get; }
        Color[,] AcceptBtn { get; }
        Color[,] CancelSendedTradeBtnImg { get; }
        Color[,] TradeWindowImg { get; }

        Color[,] TradeRequestImg { get; }
        Color[,] TradeAndPartyAcceptBtn { get; }

        Color[,] PartyInviteImg { get; }
        Color[,] StashTabLoadingImage { get; }

        Color[,] LoadImage(string imageName);
        ImageFinder GetImageFinder(string imageName);

        NotedPoints Points { get; }

        NotedImageBorders ImageBorders { get; }
    }
}
