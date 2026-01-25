package com.vsl.CineWire.dtos.movie;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;
import java.time.LocalDate;
import java.util.List;
import jakarta.validation.constraints.*;

@Data
@NoArgsConstructor
@AllArgsConstructor
public class MovieUpdateDTO {
    @NotBlank(message = "Title is required")
    @Size(max = 255, message = "Title must not exceed 255 characters")
    private String title;

    @NotBlank(message = "Description is required")
    @Size(max = 3000, message = "Description must not exceed 3000 characters")
    private String description;

    @NotNull(message = "Duration is required")
    @Min(value = 1, message = "Duration must be at least 1 minute")
    private Integer durationMinutes;

    @NotNull(message = "Release date is required")
    private LocalDate releaseDate;

    @NotEmpty(message = "At least one genre is required")
    private List<String> genres;

    @NotBlank(message = "Trailer ID is required")
    @Size(max = 50, message = "Trailer ID must not exceed 50 characters")
    private String trailerYoutubeId;

    @NotBlank(message = "Poster URL is required")
    @Size(max = 500, message = "Poster URL must not exceed 500 characters")
    private String posterUrl;

    @Size(max = 500, message = "Backdrop URL must not exceed 500 characters")
    private String backdropUrl;

    @NotNull(message = "Now Showing status is required")
    private Boolean nowShowing;
    // optional status field can be added later
}
