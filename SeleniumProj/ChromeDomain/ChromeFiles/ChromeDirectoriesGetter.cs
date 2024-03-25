using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeleniumProj.ChromeDomain.ChromeFiles
{
    public class ChromeDirectoriesGetter
    {
        public ChromeDirectoriesGetter()
        {

        }

        public List<string> GetNotRelevantDirectories()
        {
            var notRelevantDirectories = new List<string>();

            notRelevantDirectories.Add("AutofillRegex");
            notRelevantDirectories.Add("AutofillStates");
            notRelevantDirectories.Add("AutofillStrikeDatabase");
            notRelevantDirectories.Add("blob_storage");
            notRelevantDirectories.Add("BrowserMetrics");
            notRelevantDirectories.Add("BudgetDatabase");
            notRelevantDirectories.Add("coupon_db");
            notRelevantDirectories.Add("Crashpad");
            notRelevantDirectories.Add("Crowd Deny");
            notRelevantDirectories.Add("ClientSidePhishing");
            notRelevantDirectories.Add("data_reduction_proxy_leveldb");
            notRelevantDirectories.Add("DesktopSharingHub");
            notRelevantDirectories.Add("databases");
            notRelevantDirectories.Add("Download Service");
            notRelevantDirectories.Add("Extension Rules");
            notRelevantDirectories.Add("Extension Scripts");
            notRelevantDirectories.Add("Extension State");
            notRelevantDirectories.Add("Feature Engagement Tracker");
            notRelevantDirectories.Add("Feedback Reports");
            notRelevantDirectories.Add("File System");
            notRelevantDirectories.Add("FileTypePolicies");
            notRelevantDirectories.Add("FirstPartySetsPreloaded");
            notRelevantDirectories.Add("GCM Store");
            notRelevantDirectories.Add("OriginTrials");
            notRelevantDirectories.Add("JumpListIconsMostVisited");
            notRelevantDirectories.Add("JumpListIconsRecentClosed");
            notRelevantDirectories.Add("NTPSnippets");
            notRelevantDirectories.Add("OnDeviceHeadSuggestModel");
            notRelevantDirectories.Add("optimization_guide_hint_cache_store");
            notRelevantDirectories.Add("optimization_guide_model_and_features_store");
            notRelevantDirectories.Add("MEIPreload");
            notRelevantDirectories.Add("Managed Extension Settings");
            notRelevantDirectories.Add("OptimizationGuidePredictionModels");
            notRelevantDirectories.Add("OptimizationHints");
            notRelevantDirectories.Add("Pepper Data");
            notRelevantDirectories.Add("PepperFlash");
            notRelevantDirectories.Add("PKIMetadata");
            notRelevantDirectories.Add("Platform Notifications");
            notRelevantDirectories.Add("pnacl");
            notRelevantDirectories.Add("Policy");
            notRelevantDirectories.Add("Profile 1");
            notRelevantDirectories.Add("RecoveryImproved");
            notRelevantDirectories.Add("Safe Browsing");
            notRelevantDirectories.Add("Safe Browsing Network");
            notRelevantDirectories.Add("SafetyTips");
            notRelevantDirectories.Add("Search Logos");
            notRelevantDirectories.Add("Service Worker");
            notRelevantDirectories.Add("shared_proto_db");
            notRelevantDirectories.Add("Site Characteristics Database");
            notRelevantDirectories.Add("SSLErrorAssistant");
            notRelevantDirectories.Add("Subresource Filter");
            notRelevantDirectories.Add("SwReporter");
            notRelevantDirectories.Add("Sync App Settings");
            notRelevantDirectories.Add("Sync Data");
            notRelevantDirectories.Add("Sync Extension Settings");
            notRelevantDirectories.Add("ThirdPartyModuleList64");
            notRelevantDirectories.Add("TLSDeprecationConfig");
            notRelevantDirectories.Add("VideoDecodeStats");
            notRelevantDirectories.Add("Web Applications");
            notRelevantDirectories.Add("WebRTC Logs");
            notRelevantDirectories.Add("webrtc_event_logs");
            notRelevantDirectories.Add("WidevineCdm");
            notRelevantDirectories.Add("ZxcvbnData");
            notRelevantDirectories.Add("CertificateRevocation");
            notRelevantDirectories.Add("CertificateTransparency");
            notRelevantDirectories.Add("ShaderCache");
            notRelevantDirectories.Add("Code Cache");
            notRelevantDirectories.Add("GPUCache");
            notRelevantDirectories.Add("GrShaderCache");
            notRelevantDirectories.Add("Cache");
            notRelevantDirectories.Add("hyphen-data");
            notRelevantDirectories.Add("InterventionPolicyDatabase");
            notRelevantDirectories.Add("Accounts");
            notRelevantDirectories.Add("Extensions");
            notRelevantDirectories.Add("Session Storage");

            //These Directories are Needed!
            //notRelevantDirectories.Add("Local Extension Settings");
            //notRelevantDirectories.Add("Sessions");
            //notRelevantDirectories.Add("Storage");
            //notRelevantDirectories.Add("Local Storage");
            //notRelevantDirectories.Add("Network");
            //notRelevantDirectories.Add("IndexedDB");

            return notRelevantDirectories;
        }
    }
}
