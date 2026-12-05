#nullable enable

using System.CommandLine;

namespace tryAGI.OpenAI.Cli.GeneratedApi.Commands;

internal static partial class AgentsApiGroupCommand
{
    static partial void CustomizeCommand(ref Command command);

    public static Command Create()
    {
        var command = new Command(@"agents", @"Agents endpoint commands.");
                         command.Subcommands.Add(AgentsCreateAgentCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsCreateAgentAutomationCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsCreateAgentAutomationInvocationCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsCreateAgentEnvironmentCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsCreateAgentEnvironmentFileCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsCreateAgentEnvironmentTemplateCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsCreateAgentSessionCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsCreateAgentSessionAsStreamCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsCreateAgentSessionEventsCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsCreateHistoryStoreCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsCreateMemoryNoteCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsCreateMemoryStoreCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsDeleteAgentCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsDeleteAgentAutomationCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsDeleteAgentEnvironmentTemplateCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsDeleteAgentSessionCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsDeleteAgentSessionArtifactCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsDeleteHistoryStoreCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsDeleteMemoryNoteCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsGetAgentAutomationCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsGetAgentAutomationInvocationCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsListAgentAutomationInvocationsCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsListAgentAutomationsCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsListAgentEnvironmentFilesCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsListAgentEnvironmentTemplatesCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsListAgentEnvironmentsCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsListAgentSessionArtifactsCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsListAgentSessionEventsCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsListAgentSessionItemsCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsListAgentSessionSubagentItemsCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsListAgentSessionSubagentTurnItemsCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsListAgentSessionSubagentTurnsCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsListAgentSessionSubagentsCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsListAgentSessionTracesCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsListAgentSessionTurnItemsCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsListAgentSessionTurnsCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsListAgentSessionsCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsListAgentsCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsListHistoryStoreSessionsCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsListHistoryStoresCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsListMemoryNotesCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsListMemoryStoresCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsPauseAgentAutomationCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsResumeAgentAutomationCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsRetrieveAgentCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsRetrieveAgentEnvironmentCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsRetrieveAgentEnvironmentTemplateCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsRetrieveAgentSessionCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsRetrieveAgentSessionArtifactCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsRetrieveAgentSessionArtifactContentCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsRetrieveAgentSessionSubagentCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsRetrieveAgentSessionSubagentTurnCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsRetrieveAgentSessionTurnCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsRetrieveHistoryStoreCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsRetrieveMemoryNoteCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsRetrieveMemoryStoreCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsUpdateAgentCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsUpdateAgentAutomationCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsUpdateAgentEnvironmentTemplateCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsUpdateAgentSessionCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsUpdateHistoryStoreCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsUpdateMemoryNoteCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsUpdateMemoryStoreCommandApiCommand.Create());
        CustomizeCommand(ref command);
        return command;
    }
}