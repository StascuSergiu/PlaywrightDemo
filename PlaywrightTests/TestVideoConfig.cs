using PlaywrightTests.Configuration;

Console.WriteLine("=== Video Configuration Test ===");
Console.WriteLine($"Record Video: {BrowserConfiguration.BddSettings.RecordVideo}");
Console.WriteLine($"Video Path: {BrowserConfiguration.BddSettings.VideoPath}");
Console.WriteLine($"Configuration Video Settings:");
Console.WriteLine($"  - Record Video: {TestConfiguration.Videos.RecordVideo}");
Console.WriteLine($"  - Video Path: {TestConfiguration.Videos.VideoPath}");
Console.WriteLine($"  - Record On Failure: {TestConfiguration.Videos.RecordOnFailure}");
Console.WriteLine($"  - Record On Success: {TestConfiguration.Videos.RecordOnSuccess}");
Console.WriteLine($"  - FPS: {TestConfiguration.Videos.Fps}");
Console.WriteLine($"  - Quality: {TestConfiguration.Videos.Quality}");
Console.WriteLine($"  - Video Bitrate: {TestConfiguration.Videos.VideoBitrate?.ToString() ?? "Auto"}");
Console.WriteLine("=== Test Complete ===");
