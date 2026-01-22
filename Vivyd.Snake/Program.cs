using Vivyd.App;
using Vivyd.Snake;
using Vivyd.StandardGame.AppBuilder;

var app = new App().CreateGame(new(800, 800, "Snake"), Backend.DirectX);
app.Run(new MenuScene());