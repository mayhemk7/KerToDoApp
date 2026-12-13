using System.Diagnostics;
using Microsoft.AspNetCore.Components.Forms;

namespace KerToDoApp.Web.Services;

public class ModelImportService
{
    private const long MaxFileSize =
        10L * 1024 * 1024 * 1024;

    public async Task<string> ImportModelAsync(
        IBrowserFile file)
    {
        if (!Path.GetExtension(file.Name)
            .Equals(".gguf", StringComparison.OrdinalIgnoreCase))
        {
            throw new Exception("Only GGUF files are supported.");
        }

        var modelName = $"custom-{Guid.NewGuid():N}";

        var directory = Path.Combine(
            Path.GetTempPath(),
            modelName);

        Directory.CreateDirectory(directory);

        try
        {
            var modelPath = Path.Combine(
                directory, "model.gguf");

            await using (var input =
                file.OpenReadStream(MaxFileSize))
            await using (var output =
                File.Create(modelPath))
            {
                await input.CopyToAsync(output);
            }

            // Verify the GGUF file signature.
            await using (var check = File.OpenRead(modelPath))
            {
                var header = new byte[4];

                await check.ReadExactlyAsync(header);

                if (!header.SequenceEqual(
                    new byte[] { 71, 71, 85, 70 }))
                {
                    throw new Exception("Invalid GGUF file.");
                }
            }

            var modelFilePath = Path.Combine(
                directory, "Modelfile");

            await File.WriteAllTextAsync(
                modelFilePath,
                "FROM ./model.gguf");

            var startInfo = new ProcessStartInfo
            {
                FileName = "ollama",
                WorkingDirectory = directory,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            startInfo.ArgumentList.Add("create");
            startInfo.ArgumentList.Add(modelName);
            startInfo.ArgumentList.Add("-f");
            startInfo.ArgumentList.Add("Modelfile");

            using var process = Process.Start(startInfo)
                ?? throw new Exception("Unable to start Ollama.");

            var outputTask =
                process.StandardOutput.ReadToEndAsync();

            var errorTask =
                process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync();

            await outputTask;
            var error = await errorTask;

            if (process.ExitCode != 0)
            {
                throw new Exception(
                    $"Model import failed: {error}");
            }

            return modelName;
        }
        finally
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, true);
            }
        }
    }
}