package com.vsl.CineWire.dtos.movie;

import lombok.Data;
import java.time.LocalDate;
import java.util.List;

@Data
public class MovieDTO {
    private Long id;
    private String title;
    private String description;
    private Integer durationMinutes;
    private LocalDate releaseDate;
    private List<String> genres;
    private String trailerYoutubeId;
    private String posterUrl;
    private String backdropUrl;
    private Boolean nowShowing;
    private int likeCount;
    private int dislikeCount;
    private long viewCount;
    private Double imdbRating;
    private String trailerEmbedUrl;
}
