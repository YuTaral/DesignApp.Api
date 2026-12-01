// AiLab: runs parts of the app's real AI outside the API.
//
//   dotnet run --project tools/AiLab -- generate <prompts.json> <folder> [...]       PAID with --yes: library photos (Generator.cs)
//   dotnet run --project tools/AiLab -- edit|fill <...>                             PAID with --yes: image edits (ImageEditor.cs)
//   dotnet run --project tools/AiLab -- compare-images <...>                        free: compares two photos (ImageComparer.cs)
//   dotnet run --project tools/AiLab -- photo-plan <folder> <photo>... [--yes]      PAID with --yes: Build in 3D on photos (PhotoPlanner.cs)
//
// The API keys come from DesignApp.Api's user secrets and are never printed.
if (args.Length > 0 && args[0] == "generate")
{
    return await AiLab.Generator.RunAsync(args);
}

if (args.Length > 0 && args[0] == "compare-images")
{
    return await AiLab.ImageComparer.RunAsync(args);
}

if (args.Length > 0 && args[0] is "edit" or "fill")
{
    return await AiLab.ImageEditor.RunAsync(args);
}

if (args.Length > 0 && args[0] == "photo-plan")
{
    return await AiLab.PhotoPlanner.RunAsync(args);
}

Console.Error.WriteLine("Usage: generate | edit | fill | compare-images | photo-plan (see the top of Program.cs)");

return 2;
