This project provides a starting point for developing an Xperience by Kentico website, along with tools and configuration for deploying the site to the SaaS environment.

For more information visit:
https://docs.xperience.io/x/IgKQC


bellow are the commands to generate the class

dotnet new kentico-xperience-mvc --cloud -n Hyatt
dotnet new kentico-xperience-sample-mvc --cloud -n DancingGoatXperianceByAmar


dotnet new kentico-xperience-mvc --cloud -n Hyatt
dotnet kentico-xperience-dbmanager -- -s "MVRSQLKOR01W22\MVRSQLKOR01W22" -d "DancingGoatXperianceByAmar" -a "Amar123" 


dotnet run -- --kxp-codegen --type "PageContentTypes" --include "Hyatt.Home" --namespace "Hyatt.Home" --location ".\Models\WebPage\Home\"

dotnet run -- --kxp-codegen --type "PageContentTypes" --include "Hyatt.HomePageTiles" --namespace "Hyatt.HomePageTiles" 
dotnet run -- --kxp-codegen --type "PageContentTypes" --include "Hyatt.HomePageTilesContainer" --namespace "Hyatt.HomePageTilesContainer" 
dotnet run -- --kxp-codegen --type "PageContentTypes" --include "Hyatt.Banner" --namespace "Hyatt.Banner" 
dotnet run --no-build -- --kxp-codegen --type "ReusableContentTypes" --location "./Hyatt.Entities/{type}/{name}" --include "Hyatt.Banner"
dotnet run --no-build -- --kxp-codegen --type "PageContentTypes" --location "./Hyatt.Entities/{type}/{name}" --include "Hyatt.Home"
dotnet run --no-build -- --kxp-codegen --type "PageContentTypes" --location "./Hyatt.Entities/{type}/{name}" --include "Hyatt.LandingPage"

dotnet run --no-build -- --kxp-codegen --type "ReusableContentTypes" --location "./Hyatt.Entities/{type}/{name}" --include "Hyatt.Slogan"
dotnet run --no-build -- --kxp-codegen --type "ReusableContentTypes" --location "./Hyatt/{type}/{name}" --include "Hyatt.Tiles"

dotnet run --no-build -- --kxp-codegen --type "PageContentTypes" --location "./Hyatt/{type}/{name}" --include "Hyatt.HomePage"
dotnet run --no-build -- --kxp-codegen --type "PageContentTypes" --location "./Hyatt/{type}/{name}" --include "Hyatt.PointsForParadise"
dotnet run --no-build -- --kxp-codegen --type "PageContentTypes" --location "./Hyatt/{type}/{name}" --include "Hyatt.OurResorts"
dotnet run --no-build -- --kxp-codegen --type "PageContentTypes" --location "./Hyatt/{type}/{name}" --include "Hyatt.Property"
dotnet run --no-build -- --kxp-codegen --type "PageContentTypes" --location "./Hyatt/{type}/{name}" --include "Hyatt.OurTeam"

dotnet run --no-build -- --kxp-codegen --type "ReusableContentTypes" --location "./Hyatt/{type}/{name}" --include "Hyatt.OurTeamMember"
dotnet run --no-build -- --kxp-codegen --type "ReusableContentTypes" --location "./Hyatt/{type}/{name}" --include "Hyatt.PropertyGalleryImage"

dotnet run --no-build -- --kxp-codegen --type "PageContentTypes" --location "./Hyatt/{type}/{name}" --include "Hyatt.FooterSettings"



dotnet run --no-build -- --kxp-codegen --type "ReusableFieldSchemas " --location "./Hyatt/{type}/{name}" --include "Hyatt.GlobalMenuSetting" --namespace "Hyatt"

dotnet run --no-build -- --kxp-codegen --type "Classes" --location "./Hyatt/{type}/{name}/ " --include "Hyatt.Country" --namespace "Hyatt" --with-provider-class "false"
dotnet run --no-build -- --kxp-codegen --type "Classes" --location "./Hyatt/{type}/{name}/ " --include "Hyatt.GlobalSettingsKey" --namespace "Hyatt" --with-provider-class "false"
dotnet run --no-build -- --kxp-codegen --type "Classes" --location "./Hyatt/{type}/{name}/ " --include "Hyatt.ContryStateSettingsKey" --namespace "Hyatt" --with-provider-class "false"
dotnet run --no-build -- --kxp-codegen --type "Classes" --location "./Hyatt/{type}/{name}/ " --include "Hyatt.StateSettingsKey" --namespace "Hyatt" --with-provider-class "false"


dotnet run --no-build -- --kxp-codegen --type "Classes" --location "./Hyatt/{type}/{name}/ " --include "Hyatt.SeoSettings" --namespace "Hyatt" --with-provider-class "false"
dotnet run --no-build -- --kxp-codegen --type "Classes" --location "./Hyatt/{type}/{name}/ " --include "Hyatt.WebChannelSettings" --namespace "Hyatt" --with-provider-class "false"
dotnet run --no-build -- --kxp-codegen --type "Classes" --location "./Hyatt/{type}/{name}/ " --include "Hyatt.WebChannelSnippet" --namespace "Hyatt" --with-provider-class "false"
dotnet run --no-build -- --kxp-codegen --type "Classes" --location "./Hyatt/{type}/{name}/ " --include "Hyatt.StateSettingsKey" --namespace "Hyatt" --with-provider-class "false"


dotnet run --no-build -- --kxp-codegen --type "PageContentTypes" --location "./Hyatt/{type}/{name}" --include "Hyatt.Registration"


dotnet run --no-build -- --kxp-codegen --type "Classes" --location "./Hyatt/{type}/{name}/ " --include "Hyatt.CustomTableChannelSettings" --namespace "Hyatt" --with-provider-class "false"
dotnet run --no-build -- --kxp-codegen --type "Classes" --location "./Hyatt/{type}/{name}/ " --include "Hyatt.SecurityQuestionsAnswers" --namespace "Hyatt" --with-provider-class "false"
dotnet run --no-build -- --kxp-codegen --type "Classes" --location "./Hyatt/{type}/{name}/ " --include "Hyatt.SavedQuery" --namespace "Hyatt" --with-provider-class "false"


dotnet run --no-build -- --kxp-codegen --type "PageContentTypes" --location "./Hyatt/{type}/{name}" --include "Hyatt.Login"
