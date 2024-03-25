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
    public abstract class BaseConfigurationResolution : IImageConfigurationResolution
    {
        protected const string basePath = @"C:\Users\Eddie\Documents\Visual Studio 2015\Projects\PoeSearchSelenium\PoeSearchSelenium\bin\Debug";
        public abstract string Path { get; }

        //public abstract ImageFinder IsStashOpenVerification { get; }
        public abstract ImageFinder StashesDropDownArrow { get; }
        public abstract ImageFinder StashTabLoading { get; }
        public virtual ImageFinder ChatWindowOpen => new ImageFinder(ChatOpenImg, 0, 800, 400, 460);
        public virtual ImageFinder TradeWindowOpen => new ImageFinder(TradeWindowImg, 500, 750, 30, 150);
        public virtual ImageFinder AccepTradeWindowtBtn => new ImageFinder(AcceptBtn, 260, 500, 790, 890);
        public virtual ImageFinder CancelSendedTradeBtn => new ImageFinder(CancelSendedTradeBtnImg, 950, 1300, 500, 600);
        public virtual ImageFinder CancelBtnOnTradeWindow => new ImageFinder(CancelBtnOnTradeWindowImg, 750, 1000, 780, 880);

        public virtual ImageFinder RFInTown => new ImageFinder(RFInTownIcon, 1480, 1550, 980, 1040);
        public virtual ImageFinder RFOutTown => new ImageFinder(RFOutTownIcon, 1480, 1550, 980, 1040);

        public virtual ImageFinder LoadingScreenLocation => new ImageFinder(LoadingScreenId, 720, 890, 790, 850);

        public virtual ImageFinder bloodAqueductPortalToSarnLocation => new ImageFinder(bloodAqueductPortalToSarnImg, 750, 1150, 230, 350);
        public virtual ImageFinder InSarnTextInTownLocation => new ImageFinder(InSarnPortalTextInTown, 950, 1200, 50, 150);

        public virtual ImageFinder SarnTextTabLocation => new ImageFinder(SarnTextTabImg, 1700, 1850, 55, 90);
        public virtual ImageFinder HighGateLocation => new ImageFinder(HighGate, 850, 1000, 250, 350);

        public virtual ImageFinder PathOfExileWindowTitleLocation => new ImageFinder(PathOfExileWindowTitle, 0, 150, 0, 35);
        public virtual ImageFinder PathOfExileWindowGrayTitleLocation => new ImageFinder(PathOfExileWindowGrayTitle, 0, 150, 0, 35);

        public virtual ImageFinder VendorHargan => new ImageFinder(VendorHarganImg, 600, 1000, 0, 400);

        public virtual ImageFinder VendorPetrusAndVanja => new ImageFinder(VendorPetrusAndVanjaImg, 300, 700, 0, 700);

        public virtual ImageFinder HideOutVendorSellItems => new ImageFinder(HideOutVendorSellItemsImg, 1100, 1250, 250, 400);

        public virtual ImageFinderIgnoreBlack WayPoint => new ImageFinderIgnoreBlack(WayPointImg, 600, 1050, 300, 650);

        public virtual ImageFinder NewInstanceBtn => new ImageFinder(NewInstanceBtnImg, 440, 560, 305, 370);
        public virtual ImageFinder DestroyItemBtn => new ImageFinder(DestroyItemBtnImg, 1000, 1200, 520, 580);
        public virtual ImageFinder GemLevelUpPlusIcon => new ImageFinder(GemLevelUpPlusIconImg, 1800, 1900, 300, 650);

        public virtual ImageFinder StashVerificationLocation => new ImageFinder(StashVerification, 200, 400, 50, 120);
        public virtual ImageFinder Stash => new ImageFinder(StashImg, 50, 300, 80, 250);

        public virtual ImageFinder HideOutVendor => new ImageFinder(HideOutVendorVendorImg, 750, 920, 70, 150);
        //---------------------------
        public Color[,] HideOutVendorVendorImg => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\Vendor.jpg");
        public Color[,] PortalScrollImg => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\PortalScrollImg.jpg");
        public Color[,] bloodAqueductPortalToSarnImg => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\bloodAqueductPortalToSarnImg.jpg");
        public Color[,] HighGate => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\HighGate.jpg");
        public Color[,] SarnTextTabImg => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\SarnTextTabImg.jpg");
        public Color[,] PathOfExileWindowTitle => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\PathOfExileWindowTitle.jpg");
        public Color[,] PathOfExileWindowGrayTitle => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\PathOfExileWindowGrayTitle.jpg");
        public Color[,] InSarnPortalTextInTown => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\InSarnPortalTextInTown.jpg");
        public Color[,] VendorPetrusAndVanjaImg => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\VendorPetarusAndVanja.jpg");
        public Color[,] WayPointImg => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\WayPoint.jpg");
        public Color[,] HideOutVendorSellItemsImg => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\VendorSellItemsImg.jpg");
        public Color[,] DestroyItemBtnImg => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\DestroyItemBtn.jpg");
        public Color[,] VendorHarganImg => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\VendorHargan.jpg");

        public Color[,] GemLevelUpPlusIconImg => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\GemLevelUpPlusIcon.jpg");
        public Color[,] UpdateWindowLanguage => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\UpdateWindowLanguage.jpg");
        public Color[,] UpdateWindowLaunch => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\UpdateWindowLaunch.jpg");
        //---------------------------

        public Color[,] RFInTownIcon => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\RFInTown.jpg");
        public Color[,] RFOutTownIcon => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\RFOutTown.jpg");


        public Color[,] StashImg => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\Stash.jpg");
        public Color[,] StashVerification => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\IsStashOpenVerification.jpg");
        public Color[,] StashDropDownImage => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\StashesDropDownArrow.jpg");

        public Color[,] NewInstanceBtnImg => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\NewInstanceBtn.jpg");
        public Color[,] LoadingScreenId => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\LoadingScreenGoldenShape.jpg");
        public Color[,] ChatOpenImg => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\ChatOpen.jpg");
        public Color[,] InventoryImg => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\Inventory.jpg");

        public Color[,] CancelBtnOnTradeWindowImg => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\CancelBtnOnTradeWindow.jpg");
        public Color[,] AcceptBtn => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\AcceptBtn.jpg");
        public Color[,] CancelSendedTradeBtnImg => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\CancelSendedTradeBtn.jpg");
        public Color[,] TradeWindowImg => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\TradeWindow.jpg");

        public Color[,] TradeRequestImg => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\TradeRequest.jpg");
        public Color[,] TradeAndPartyAcceptBtn => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\TradeAndPArtyAcceptBtn.jpg");

        public Color[,] PartyInviteImg => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\PartyInvite.jpg");
        public Color[,] StashTabLoadingImage => ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\StashTabLoadingImageSmall.jpg");

        public Color[,] LoadImage(string imageName)
        {
            return ImageAnalyzer.GetImage($@"{basePath}\Data\Images\{Path}\{imageName}");
        }

        public ImageFinder GetImageFinder(string imageName)
        {
            Color[,] imgMatrix = LoadImage(imageName);
            return new ImageFinder(imgMatrix);
        }

        private ImageBorders m_ResolutionBorders = null;

        public virtual ImageBorders ResolutionBorders
        {
            get
            {
                if (m_ResolutionBorders == null)
                    m_ResolutionBorders = new ImageBorders(0, 1080, 0, 1920);

                return m_ResolutionBorders;
            }
        }

        protected  NotedPoints m_Points = null;

        public virtual NotedPoints Points
        {
            get
            {
                if (m_Points == null)
                    m_Points = new NotedPoints();
                return m_Points;
            }
        }

        protected NotedImageBorders m_ImageBorders = null;

        public virtual NotedImageBorders ImageBorders
        {
            get
            {
                if (m_ImageBorders == null)
                    m_ImageBorders = new NotedImageBorders();
                return m_ImageBorders;
            }
        }
    }
}
