using liidimittari.Services;
using Microsoft.AspNetCore.Components;

namespace liidimittari.Components;

public abstract class LanguageAwarePage : ComponentBase, IDisposable
{
    [Inject] private UiLanguageService Language { get; set; } = default!;

    protected override void OnInitialized()
    {
        Language.OnChange += HandleLanguageChanged;
    }

    private void HandleLanguageChanged() => _ = InvokeAsync(StateHasChanged);

    public void Dispose() => Language.OnChange -= HandleLanguageChanged;
}
