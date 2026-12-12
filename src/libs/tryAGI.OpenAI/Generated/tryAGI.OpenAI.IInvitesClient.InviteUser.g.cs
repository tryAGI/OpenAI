#nullable enable

namespace tryAGI.OpenAI
{
    public partial interface IInvitesClient
    {
        /// <summary>
        /// Create invite<br/>
        /// Create an invite for a user to the organization. The invite must be accepted by the user before they have access to the organization.<br/>
        /// Admin API keys currently cannot create invites with `role=owner`, even if the key has all permissions and was created by an organization owner. To invite an organization owner, use the [Members page](https://platform.openai.com/settings/organization/team) while signed in as an organization owner.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.Invite> InviteUserAsync(

            global::tryAGI.OpenAI.InviteRequest request,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create invite<br/>
        /// Create an invite for a user to the organization. The invite must be accepted by the user before they have access to the organization.<br/>
        /// Admin API keys currently cannot create invites with `role=owner`, even if the key has all permissions and was created by an organization owner. To invite an organization owner, use the [Members page](https://platform.openai.com/settings/organization/team) while signed in as an organization owner.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.AutoSDKHttpResponse<global::tryAGI.OpenAI.Invite>> InviteUserAsResponseAsync(

            global::tryAGI.OpenAI.InviteRequest request,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create invite<br/>
        /// Create an invite for a user to the organization. The invite must be accepted by the user before they have access to the organization.<br/>
        /// Admin API keys currently cannot create invites with `role=owner`, even if the key has all permissions and was created by an organization owner. To invite an organization owner, use the [Members page](https://platform.openai.com/settings/organization/team) while signed in as an organization owner.
        /// </summary>
        /// <param name="email">
        /// Send an email to this address
        /// </param>
        /// <param name="role">
        /// `owner` or `reader`
        /// </param>
        /// <param name="projects">
        /// An array of projects to which membership is granted at the same time the org invite is accepted. If omitted, the user will be invited to the default project for compatibility with legacy behavior. If empty list is passed, the user will not be invited to any projects, including the default one.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.Invite> InviteUserAsync(
            string email,
            global::tryAGI.OpenAI.InviteRequestRole role,
            global::System.Collections.Generic.IList<global::tryAGI.OpenAI.InviteRequestProject>? projects = default,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}