#nullable enable

using System.CommandLine;

namespace tryAGI.OpenAI.Cli.GeneratedApi.Commands;

internal static partial class DefaultApiGroupCommand
{
    static partial void CustomizeCommand(ref Command command);

    public static Command Create()
    {
        var command = new Command(@"default", @"default endpoint commands.");
                         command.Subcommands.Add(AddanexternalkeyconfigforanorganizationCommandApiCommand.Create());
                         command.Subcommands.Add(AdminApiKeysCreateCommandApiCommand.Create());
                         command.Subcommands.Add(AdminApiKeysDeleteCommandApiCommand.Create());
                         command.Subcommands.Add(AdminApiKeysGetCommandApiCommand.Create());
                         command.Subcommands.Add(AdminApiKeysListCommandApiCommand.Create());
                         command.Subcommands.Add(CancelChatSessionMethodCommandApiCommand.Create());
                         command.Subcommands.Add(CreateChatSessionMethodCommandApiCommand.Create());
                         command.Subcommands.Add(CreateContainerCommandApiCommand.Create());
                         command.Subcommands.Add(CreateContainerFileCommandApiCommand.Create());
                         command.Subcommands.Add(CreatePlatformworkloadidentityfederationruleCommandApiCommand.Create());
                         command.Subcommands.Add(CreatePlatformworkloadidentityproviderCommandApiCommand.Create());
                         command.Subcommands.Add(CreateWebhookEndpointCommandApiCommand.Create());
                         command.Subcommands.Add(CreateahealthalertruleCommandApiCommand.Create());
                         command.Subcommands.Add(CreateanAPIkeyforaserviceaccountCommandApiCommand.Create());
                         command.Subcommands.Add(CreateanexternalstorageconfigurationCommandApiCommand.Create());
                         command.Subcommands.Add(CreateaprojecthealthalertruleCommandApiCommand.Create());
                         command.Subcommands.Add(CreatecontentprovenancecheckCommandApiCommand.Create());
                         command.Subcommands.Add(DeleteContainerCommandApiCommand.Create());
                         command.Subcommands.Add(DeleteContainerFileCommandApiCommand.Create());
                         command.Subcommands.Add(DeletePlatformworkloadidentityfederationruleCommandApiCommand.Create());
                         command.Subcommands.Add(DeletePlatformworkloadidentityproviderCommandApiCommand.Create());
                         command.Subcommands.Add(DeleteThreadMethodCommandApiCommand.Create());
                         command.Subcommands.Add(DeleteWebhookEndpointCommandApiCommand.Create());
                         command.Subcommands.Add(DeleteahealthalertruleCommandApiCommand.Create());
                         command.Subcommands.Add(DeleteanexternalkeyconfigfortheuserSorganizationCommandApiCommand.Create());
                         command.Subcommands.Add(DeleteanexternalstorageconfigurationCommandApiCommand.Create());
                         command.Subcommands.Add(DeleteaprojecthealthalertruleCommandApiCommand.Create());
                         command.Subcommands.Add(DeleteorganizationspendlimitCommandApiCommand.Create());
                         command.Subcommands.Add(DeleteprojectspendlimitCommandApiCommand.Create());
                         command.Subcommands.Add(GetOrganizationProfileCommandApiCommand.Create());
                         command.Subcommands.Add(GetThreadMethodCommandApiCommand.Create());
                         command.Subcommands.Add(GetanexternalstorageconfigurationCommandApiCommand.Create());
                         command.Subcommands.Add(GetorganizationspendlimitCommandApiCommand.Create());
                         command.Subcommands.Add(GetorganizationtextwatermarkingsettingsCommandApiCommand.Create());
                         command.Subcommands.Add(GetprojectsafetyalertCommandApiCommand.Create());
                         command.Subcommands.Add(GetprojectspendlimitCommandApiCommand.Create());
                         command.Subcommands.Add(GetprojecttextwatermarkingsettingsCommandApiCommand.Create());
                         command.Subcommands.Add(GetsafetycaseCommandApiCommand.Create());
                         command.Subcommands.Add(ListContainerFilesCommandApiCommand.Create());
                         command.Subcommands.Add(ListContainersCommandApiCommand.Create());
                         command.Subcommands.Add(ListPlatformworkloadidentityfederationrulesCommandApiCommand.Create());
                         command.Subcommands.Add(ListPlatformworkloadidentityprovidersCommandApiCommand.Create());
                         command.Subcommands.Add(ListThreadItemsMethodCommandApiCommand.Create());
                         command.Subcommands.Add(ListThreadsMethodCommandApiCommand.Create());
                         command.Subcommands.Add(ListWebhookEndpointsCommandApiCommand.Create());
                         command.Subcommands.Add(ListWebhookEventTypesCommandApiCommand.Create());
                         command.Subcommands.Add(ListexternalstorageconfigurationsCommandApiCommand.Create());
                         command.Subcommands.Add(ListhealthalertrulesCommandApiCommand.Create());
                         command.Subcommands.Add(ListprojecthealthalertrulesCommandApiCommand.Create());
                         command.Subcommands.Add(ListtheexternalkeyconfigsregisteredontheuserSorganizationCommandApiCommand.Create());
                         command.Subcommands.Add(OrganizationDecisionsusageCommandApiCommand.Create());
                         command.Subcommands.Add(RetrieveContainerCommandApiCommand.Create());
                         command.Subcommands.Add(RetrieveContainerFileCommandApiCommand.Create());
                         command.Subcommands.Add(RetrieveContainerFileContentCommandApiCommand.Create());
                         command.Subcommands.Add(RetrievePlatformworkloadidentityfederationruleCommandApiCommand.Create());
                         command.Subcommands.Add(RetrievePlatformworkloadidentityproviderCommandApiCommand.Create());
                         command.Subcommands.Add(RetrieveWebhookEndpointCommandApiCommand.Create());
                         command.Subcommands.Add(RetrieveahealthalertCommandApiCommand.Create());
                         command.Subcommands.Add(RetrieveahealthalertruleCommandApiCommand.Create());
                         command.Subcommands.Add(RetrieveanexternalkeyregistrationCommandApiCommand.Create());
                         command.Subcommands.Add(RetrieveaprojecthealthalertCommandApiCommand.Create());
                         command.Subcommands.Add(RetrieveaprojecthealthalertruleCommandApiCommand.Create());
                         command.Subcommands.Add(RetrieveorganizationAPIkeysettingsCommandApiCommand.Create());
                         command.Subcommands.Add(RetrieveorganizationservicetiersettingsCommandApiCommand.Create());
                         command.Subcommands.Add(RetrieveprojectservicetiersettingsCommandApiCommand.Create());
                         command.Subcommands.Add(RotateWebhookEndpointSigningSecretCommandApiCommand.Create());
                         command.Subcommands.Add(TestWebhookEndpointCommandApiCommand.Create());
                         command.Subcommands.Add(UpdateOrganizationProfileCommandApiCommand.Create());
                         command.Subcommands.Add(UpdatePlatformworkloadidentityfederationruleCommandApiCommand.Create());
                         command.Subcommands.Add(UpdatePlatformworkloadidentityproviderCommandApiCommand.Create());
                         command.Subcommands.Add(UpdateWebhookEndpointCommandApiCommand.Create());
                         command.Subcommands.Add(UpdateahealthalertruleCommandApiCommand.Create());
                         command.Subcommands.Add(UpdateaprojecthealthalertruleCommandApiCommand.Create());
                         command.Subcommands.Add(UpdateorganizationAPIkeysettingsCommandApiCommand.Create());
                         command.Subcommands.Add(UpdateorganizationservicetiersettingsCommandApiCommand.Create());
                         command.Subcommands.Add(UpdateorganizationspendlimitCommandApiCommand.Create());
                         command.Subcommands.Add(UpdateorganizationtextwatermarkingsettingsCommandApiCommand.Create());
                         command.Subcommands.Add(UpdateprojectservicetiersettingsCommandApiCommand.Create());
                         command.Subcommands.Add(UpdateprojectspendlimitCommandApiCommand.Create());
                         command.Subcommands.Add(UpdateprojecttextwatermarkingsettingsCommandApiCommand.Create());
                         command.Subcommands.Add(ValidateanexternalkeyconfigfortheuserSorganizationCommandApiCommand.Create());
                         command.Subcommands.Add(ValidateanexternalstorageconfigurationCommandApiCommand.Create());
        CustomizeCommand(ref command);
        return command;
    }
}