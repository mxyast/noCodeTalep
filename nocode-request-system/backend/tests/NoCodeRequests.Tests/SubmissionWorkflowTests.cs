using NoCodeRequests.Domain.Enums;
using NoCodeRequests.Domain.Workflow;

namespace NoCodeRequests.Tests;

public class SubmissionWorkflowTests
{
    [Fact]
    public void Transition_FromDraftToSubmitted_ReturnsPendingApproval()
    {
        var result = SubmissionWorkflow.Transition(SubmissionStatus.Draft, WorkflowAction.Submitted);
        Assert.Equal(SubmissionStatus.PendingApproval, result);
    }

    [Fact]
    public void Transition_FromPendingApprovalToApproved_ReturnsApproved()
    {
        var result = SubmissionWorkflow.Transition(SubmissionStatus.PendingApproval, WorkflowAction.Approved);
        Assert.Equal(SubmissionStatus.Approved, result);
    }

    [Fact]
    public void Transition_FromPendingApprovalToRejected_ReturnsRejected()
    {
        var result = SubmissionWorkflow.Transition(SubmissionStatus.PendingApproval, WorkflowAction.Rejected);
        Assert.Equal(SubmissionStatus.Rejected, result);
    }

    [Theory]
    [InlineData(SubmissionStatus.Draft, WorkflowAction.Approved)]
    [InlineData(SubmissionStatus.Draft, WorkflowAction.Rejected)]
    [InlineData(SubmissionStatus.PendingApproval, WorkflowAction.Submitted)]
    [InlineData(SubmissionStatus.Approved, WorkflowAction.Rejected)]
    [InlineData(SubmissionStatus.Approved, WorkflowAction.Approved)]
    [InlineData(SubmissionStatus.Rejected, WorkflowAction.Approved)]
    public void Transition_InvalidTransition_ThrowsInvalidOperationException(
        SubmissionStatus current,
        WorkflowAction action)
    {
        Assert.Throws<InvalidOperationException>(() =>
            SubmissionWorkflow.Transition(current, action));
    }
}