using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.JSInterop;

namespace Portfolio.Shared;

public abstract class ThemeLayoutBase : LayoutComponentBase, IAsyncDisposable
{
    [Inject] protected IJSRuntime JS { get; set; } = default!;
    [Inject] protected NavigationManager Nav { get; set; } = default!;

    // each layout specifies its own module path
    protected abstract string ModulePath { get; }

    private IJSObjectReference? _module;

    protected override void OnInitialized() => Nav.LocationChanged += OnLocationChanged;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        Console.WriteLine($"[ThemeLayoutBase] OnAfterRenderAsync firstRender={firstRender}");
        if (firstRender)
        {
            _module = await JS.InvokeAsync<IJSObjectReference>("import", ModulePath);
            Console.WriteLine($"[ThemeLayoutBase] module imported from {ModulePath}");
            await _module.InvokeVoidAsync("init");
        }
    }

    private async void OnLocationChanged(object? sender, LocationChangedEventArgs e)
    {
        if (_module is not null)
        {
            try { await _module.InvokeVoidAsync("run"); }
            catch (JSDisconnectedException) { }
        }
    }

    public async ValueTask DisposeAsync()
    {
        Nav.LocationChanged -= OnLocationChanged;
        if (_module is not null)
        {
            try
            {
                await _module.InvokeVoidAsync("dispose");
                await _module.DisposeAsync();
            }
            catch (JSDisconnectedException) { }
        }
    }
}