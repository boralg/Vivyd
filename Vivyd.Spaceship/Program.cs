using Vivyd.App;
using Vivyd.Spaceship;
using Vivyd.StandardGame.AppBuilder;
using Vivyd.Spritesheets.AppBuilder;

var app = new App().CreateGame(new(1280, 720, "Spaceship"), Backend.DirectX)
    .AddSpritesheets();
app.Run(new MenuScene());