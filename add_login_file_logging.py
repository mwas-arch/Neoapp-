from pathlib import Path
import shutil
import sys

file = Path("StoreOperations.Api/Program.cs")

if not file.exists():
    sys.exit("ERROR: Program.cs was not found. Run this from the project root.")

source = file.read_text(encoding="utf-8")

old = '''catch (Exception exception)
    {
        logger.LogError(exception,
            "Login failed during stage: {LoginStage}", stage);

        return Results.Problem(
            title: "Login failed",
            detail: "An unexpected server error occurred. Please try again later.",
            statusCode: StatusCodes.Status500InternalServerError);
    }'''

new = '''catch (Exception exception)
    {
        logger.LogError(exception,
            "Login failed during stage: {LoginStage}", stage);

        try
        {
            var logDirectory = Path.Combine(
                AppContext.BaseDirectory, "logs");

            Directory.CreateDirectory(logDirectory);

            var logFile = Path.Combine(
                logDirectory, "login-errors.log");

            var logEntry =
                $"Time: {DateTime.UtcNow:O}{Environment.NewLine}" +
                $"Stage: {stage}{Environment.NewLine}" +
                $"Exception: {exception}{Environment.NewLine}" +
                "----------------------------------------" +
                Environment.NewLine;

            await File.AppendAllTextAsync(logFile, logEntry);
        }
        catch (Exception loggingException)
        {
            logger.LogError(loggingException,
                "Could not write the login error file.");
        }

        return Results.Problem(
            title: "Login failed",
            detail: "An unexpected server error occurred. Please try again later.",
            statusCode: StatusCodes.Status500InternalServerError);
    }'''

if new in source:
    sys.exit("No changes needed: file logging is already configured.")

if source.count(old) != 1:
    sys.exit(
        "ERROR: Expected login catch block was not found exactly once. "
        "No changes were made."
    )

backup = file.with_suffix(".cs.before-file-logging.bak")
shutil.copy2(file, backup)

file.write_text(source.replace(old, new, 1), encoding="utf-8")

print("SUCCESS: Login file logging added.")
print(f"Backup: {backup}")
print(f"Updated: {file}")
