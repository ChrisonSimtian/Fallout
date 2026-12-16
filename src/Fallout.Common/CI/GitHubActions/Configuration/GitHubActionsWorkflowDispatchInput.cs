namespace Fallout.Common.CI.GitHubActions.Configuration;

/// <summary>
/// One input in the <c>workflow_dispatch</c> trigger of a generated workflow.
/// <see cref="GitHubActionsAttribute"/> builds it from a <see cref="GitHubActionsInputAttribute"/>
/// or from an obsolete <c>OnWorkflowDispatch*Inputs</c> entry.
/// </summary>
public class GitHubActionsWorkflowDispatchInput
{
    /// <summary>
    /// The input name as it appears in the workflow YAML.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// The input type. Obsolete string-array inputs use <see cref="GitHubActionsInputType.String"/>.
    /// </summary>
    public GitHubActionsInputType Type { get; set; }

    /// <summary>
    /// Whether the user must provide a value when the workflow is dispatched.
    /// </summary>
    public bool Required { get; set; }

    /// <summary>
    /// The default value, written to the YAML as is. <c>null</c> writes no default.
    /// </summary>
    public string Default { get; set; }

    /// <summary>
    /// The choices of a <see cref="GitHubActionsInputType.Choice"/> input, in output order.
    /// Empty for every other type.
    /// </summary>
    public string[] Options { get; set; } = new string[0];

    /// <summary>
    /// The text GitHub shows next to the input. <c>null</c> writes no description.
    /// </summary>
    public string Description { get; set; }
}
