using NoCodeRequests.Domain.Enums;

namespace NoCodeRequests.Domain.Workflow;

public static class SubmissionWorkflow
{
    private static readonly Dictionary<(SubmissionStatus From, WorkflowAction Action), SubmissionStatus> Transitions = new()
    {
        [(SubmissionStatus.Draft, WorkflowAction.Submitted)] = SubmissionStatus.PendingApproval,
        [(SubmissionStatus.PendingApproval, WorkflowAction.Approved)] = SubmissionStatus.Approved,
        [(SubmissionStatus.PendingApproval, WorkflowAction.Rejected)] = SubmissionStatus.Rejected
    };

    public static SubmissionStatus Transition(SubmissionStatus current, WorkflowAction action)
    {
        if (!Transitions.TryGetValue((current, action), out var next))
            throw new InvalidOperationException($"'{current}' durumundan '{action}' işlemi yapılamaz.");

        return next;
    }
}