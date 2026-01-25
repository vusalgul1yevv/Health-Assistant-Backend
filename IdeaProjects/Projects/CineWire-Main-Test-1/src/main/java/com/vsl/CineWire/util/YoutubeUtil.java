package com.vsl.CineWire.util;

import java.util.regex.Matcher;
import java.util.regex.Pattern;

public class YoutubeUtil {
private static final Pattern YOUTUBE_PATTERN = Pattern.compile(
"(?:youtube\\.com/(?:watch\\?v=|embed/)|youtu\\.be/)([a-zA-Z0-9_-]{11})");

public static String extractVideoId(String url) {
if (url == null) {
throw new IllegalArgumentException("YouTube URL cannot be null");
}

Matcher matcher = YOUTUBE_PATTERN.matcher(url);

if (matcher.find()) {
return matcher.group(1);
}

throw new IllegalArgumentException("Invalid YouTube URL");
}
}
