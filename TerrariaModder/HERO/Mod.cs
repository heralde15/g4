using Terraria;
using TerrariaModder.Core;
using TerrariaModder.Core.Config;
using TerrariaModder.Core.Logging;
using TerrariaModder.Core.UI;
using TerrariaModder.Core.UI.Widgets;

namespace HERO
{
    public sealed class HeroConfig : ModConfig
    {
        public override int Version => 1;

        [Client, Label("HERO enabled"), Description("Enable or disable the HERO panel.")]
        public bool Enabled { get; set; } = true;

        [Client, Label("Show status on open"), Description("Display a short status message when opening the panel.")]
        public bool ShowStatus { get; set; } = true;
    }

    public sealed class Mod : ModBase
    {
        private ILogger _log;
        private HeroConfig _config;
        private DraggablePanel _panel;

        public override void Initialize(ModContext context)
        {
            _log = context.Logger;
            _config = context.GetConfig<HeroConfig>();

            _panel = new DraggablePanel("hero-main", "HERO - TerrariaModder", 430, 310);
            _panel.RegisterDrawCallback(DrawPanel);

            context.RegisterKeybind(
                "toggle-panel",
                "Toggle HERO Panel",
                "Open or close the HERO panel",
                "F8",
                TogglePanel);

            context.RegisterCommand("status", "Show HERO compatibility status", args =>
            {
                CommandRegistry.Write("HERO 0.1.0 - TerrariaModder adapter loaded.");
            });

            _log.Info("HERO TerrariaModder adapter initialized.");
            Main.NewText("[HERO] Adaptador cargado. Pulsa F8 para abrir el panel.", 100, 220, 255);
        }

        private void TogglePanel()
        {
            if (_config == null || !_config.Enabled || _panel == null)
                return;

            _panel.Toggle();

            if (_config.ShowStatus)
                Main.NewText("[HERO] Panel " + (_panel.IsVisible ? "abierto" : "cerrado") + ".", 100, 220, 255);
        }

        private void DrawPanel()
        {
            if (_panel == null || !_panel.BeginDraw())
                return;

            var layout = new StackLayout(
                _panel.ContentX,
                _panel.ContentY,
                _panel.ContentWidth,
                spacing: 7);

            layout.SectionHeader("Estado del adaptador");
            layout.Button("HERO está cargado en TerrariaModder");
            layout.Button("Framework objetivo: TerrariaModder 0.4.4");
            layout.Button("Atajo del panel: F8");

            layout.SectionHeader("Módulos en proceso de adaptación");
            layout.Button("Jugador / Movimiento");
            layout.Button("Mundo / WorldEdit");
            layout.Button("Items / Inventario");
            layout.Button("Teletransporte");
            layout.Button("Consola / Registros");

            _panel.EndDraw();
        }

        public override void Unload()
        {
            _panel?.UnregisterDrawCallback();
            _panel = null;
            _log?.Info("HERO TerrariaModder adapter unloaded.");
        }
    }
}
