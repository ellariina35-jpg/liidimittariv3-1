using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using System.Text.Json;
using liidimittari.Models;
using liidimittari.Services;

namespace liidimittari.Components.Pages;

public partial class CustomerDetails
{
    [Parameter] public Guid Id { get; set; }

    private string originalSnapshot = string.Empty;

    private Customer? editableCustomer;
    private CustomerProcessStatus originalStatus;
    private bool showStatusEditor;
    private string statusNote = string.Empty;
    private bool needsAction;

    protected override async Task OnParametersSetAsync()
    {
        var current = await CustomerStore.GetByIdAsync(Id);
        editableCustomer = current is null ? null : CloneCustomer(current);

        if (editableCustomer is null)
        {
            return;
        }

        originalStatus = editableCustomer.ProcessStatus;

        if (editableCustomer.Contacts.Count == 0)
        {
            editableCustomer.Contacts.Add(new CustomerContact { PhoneNumbers = [string.Empty] });
        }

        originalSnapshot = JsonSerializer.Serialize(editableCustomer);
    }

    [Inject] private AuthenticationStateProvider AuthState { get; set; } = default!;

    private string DisplayCreatedBy(string? createdBy) =>
        string.IsNullOrWhiteSpace(createdBy) || createdBy == "Unknown" ? Lang.T("Unknown") : createdBy;

    private async Task<string> GetCurrentUserNameAsync()
    {
        var user = (await AuthState.GetAuthenticationStateAsync()).User;
        var name = user.Identity?.IsAuthenticated == true ? user.Identity.Name : null;
        return string.IsNullOrWhiteSpace(name) ? "Unknown" : name.Trim();
    }

    private void ToggleStatusEditor() => showStatusEditor = !showStatusEditor;

    private void AddContact()
    {
        if (editableCustomer is null) return;
        editableCustomer.Contacts.Add(new CustomerContact { PhoneNumbers = [string.Empty] });
    }

    private void RemoveContact(int contactIndex)
    {
        if (editableCustomer is null) return;
        if (contactIndex < 0 || contactIndex >= editableCustomer.Contacts.Count) return;

        editableCustomer.Contacts.RemoveAt(contactIndex);
    }

    private void AddPhone(int contactIndex)
    {
        if (editableCustomer is null) return;
        if (contactIndex < 0 || contactIndex >= editableCustomer.Contacts.Count) return;

        editableCustomer.Contacts[contactIndex].PhoneNumbers.Add(string.Empty);
    }

    private void RemovePhone(int contactIndex, int phoneIndex)
    {
        if (editableCustomer is null) return;
        if (contactIndex < 0 || contactIndex >= editableCustomer.Contacts.Count) return;

        var phones = editableCustomer.Contacts[contactIndex].PhoneNumbers;
        if (phoneIndex < 0 || phoneIndex >= phones.Count) return;

        phones.RemoveAt(phoneIndex);
    }

    private void SetPhoneNumber(int contactIndex, int phoneIndex, string? value)
    {
        if (editableCustomer is null) return;
        if (contactIndex < 0 || contactIndex >= editableCustomer.Contacts.Count) return;

        var phones = editableCustomer.Contacts[contactIndex].PhoneNumbers;
        if (phoneIndex < 0 || phoneIndex >= phones.Count) return;

        phones[phoneIndex] = PhoneNumberRules.Sanitize(value);
    }

    private async Task Save()
    {
        if (editableCustomer is null) return;

        var statusChanged = editableCustomer.ProcessStatus != originalStatus;

        if (statusChanged)
        {
            if (string.IsNullOrWhiteSpace(statusNote))
            {
                Notices.Show(Lang.T("StatusNoteRequired"), NoticeKind.Error);
                return;
            }

            if (!originalStatus.CanTransitionTo(editableCustomer.ProcessStatus))
            {
                Notices.Show(Lang.T("StatusChangeNotAllowed"), NoticeKind.Error);
                return;
            }

            editableCustomer.StatusUpdates.Add(new CustomerStatusUpdate
            {
                CreatedAt = DateTime.UtcNow,
                Status = editableCustomer.ProcessStatus,
                Note = statusNote.Trim(),
                CreatedBy = await GetCurrentUserNameAsync(),
                NeedsAction = needsAction
            });
        }
        else if (JsonSerializer.Serialize(editableCustomer) == originalSnapshot)
        {
            Notices.Show(Lang.T("NoChangesMade"), NoticeKind.Info);
            return;
        }

        var saved = await CustomerStore.UpdateAsync(editableCustomer);
        Notices.Show(saved ? Lang.T("DataChanged") : Lang.T("SaveFailed"),
            saved ? NoticeKind.Success : NoticeKind.Error);

        if (saved)
        {
            originalSnapshot = JsonSerializer.Serialize(editableCustomer);
        }

        if (saved && statusChanged)
        {
            originalStatus = editableCustomer.ProcessStatus;
            statusNote = string.Empty;
            needsAction = false;
            showStatusEditor = false;
        }
    }

    private void Back() => Navigation.NavigateTo("/customers");

    private static Customer CloneCustomer(Customer source) =>
        new()
        {
            Id = source.Id,
            CreatedAt = source.CreatedAt,
            CreatedBy = source.CreatedBy,
            CustomerName = source.CustomerName,
            City = source.City,
            Revenue = source.Revenue,
            ProcessStatus = source.ProcessStatus,
            Contacts = source.Contacts.Select(c => new CustomerContact
            {
                Id = c.Id,
                Name = c.Name,
                Title = c.Title,
                Email = c.Email,
                PhoneNumbers = c.PhoneNumbers.ToList()
            }).ToList(),
            StatusUpdates = source.StatusUpdates.Select(s => new CustomerStatusUpdate
            {
                Id = s.Id,
                CreatedAt = s.CreatedAt,
                Status = s.Status,
                Note = s.Note,
                CreatedBy = s.CreatedBy,
                NeedsAction = s.NeedsAction
            }).ToList()
        };
}
