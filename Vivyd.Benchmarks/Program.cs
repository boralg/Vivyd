using Vivyd;
using Vivyd.App;
using Vivyd.Benchmarks;
using Vivyd.Graphics;
using Vivyd.StandardGame.AppBuilder;
using Vivyd.Loops.AppBuilder;
using Vivyd.Rendering.SpriteRendering;
using System;
using Vivyd.Windowing;

static class Program
{
    static IServiceStore services;

    static List<Circle> circles = new();
    static List<SpriteTexture> textures = new();

    static Random random;

    static BenchmarkRenderer renderer;

    static float newPacketTimer = 0, measureTimer = 0;
    static int stepsTaken = 1;

    static int numTextures = 2;
    static int spritesPerStep = 1_000;
    static int numSteps = 20;
    static int delay = 5;
    static float measureDelay = 1;

    static void Main(string[] args)
    {
        var app = new App().CreateGame(new(1280, 720, "Benchmark"), Backend.DirectX);
        services = app.Services;

        if (args.Length > 0)
        {
            numTextures = int.Parse(args[1]);
            spritesPerStep = int.Parse(args[3]);
            numSteps = int.Parse(args[5]);
            delay = int.Parse(args[7]);
            int measuresPerSec = int.Parse(args[9]);

            measureDelay = 1f / measuresPerSec;

            renderer = args.Length == 11 ? new BatchedRenderer(services) : new DirectRenderer(services);
            if (args.Length == 11) Console.WriteLine("batch");
        }
        else
        {
            renderer = new DirectRenderer(services);
        }

        random = new();
        CreateTextures(numTextures);
        CreateCircles(spritesPerStep);

        Console.WriteLine($"===={circles.Count}====");


        //renderer = new BatchedRenderer(services);

        app.Run(Update, Draw);
    }

    static void CreateTextures(int numTextures)
    {
        CircleFactory circleFactory = new(services.Get<ITextureFactory>());
        for (int i = 0; i < numTextures; i++)
        {
            textures.Add(new(circleFactory.Create(20,
                new((float)random.NextDouble(), (float)random.NextDouble(), (float)random.NextDouble(), 0.2f))));
        }
    }

    static void CreateCircles(int numCircles)
    {
        foreach (var texture in textures)
        {
            for (int i = 0; i < numCircles / textures.Count; i++)
            {
                circles.Add(new Circle
                {
                    position = new(random.Next(0, 1280), random.Next(0, 720)),
                    texture = texture
                });
            }
        }
    }

    static void Update(Time time)
    {
        newPacketTimer += time.DeltaTime;
        measureTimer += time.DeltaTime;

        while (newPacketTimer > delay)
        {
            newPacketTimer -= delay;
            measureTimer -= measureDelay;

            stepsTaken++;
            if (stepsTaken > numSteps)
            {
                services.Get<IApp>().Close();
            }

            CreateCircles(spritesPerStep);
            Console.WriteLine($"===={circles.Count}====");
        }

        while (measureTimer > measureDelay)
        {
            measureTimer -= measureDelay;
            Console.WriteLine(1 / time.DeltaTime);
        }
    }

    static void Draw(Time time)
    {
        renderer.Draw(circles);
        services.Get<IWindow>().SwapChain.SwapBuffers();
    }
}

