package com.vsl.CineWire.entities;

import com.vsl.CineWire.entities.enums.UserRole;
import jakarta.persistence.*;
import lombok.AllArgsConstructor;
import lombok.Getter;
import lombok.NoArgsConstructor;
import lombok.Setter;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(
name = "users",
uniqueConstraints = {
@UniqueConstraint(columnNames = "email"),
@UniqueConstraint(columnNames = "username")
    }
)
@Getter
@Setter
@NoArgsConstructor
@AllArgsConstructor
public class User {
@Id
@GeneratedValue(strategy = GenerationType.IDENTITY)
@Column(name = "id")
private Long id;

@Column(name = "email", nullable = false, length = 255)
private String email;

@Column(name = "username", nullable = false, length = 100)
private String username;

@Column(name = "password", nullable = false, length = 255)
private String password;

@Enumerated(EnumType.STRING)
@Column(name = "role", nullable = false, length = 20)
private UserRole role;

@Column(name = "verified", nullable = false)
private boolean verified = false;

@OneToMany(mappedBy = "user", cascade = CascadeType.ALL, orphanRemoval = true)
private List<UserCoupon> coupons = new ArrayList<>();

@Column(name = "created_at", nullable = false)
private LocalDateTime createdAt;

@PrePersist
void onCreate() {
    this.createdAt = LocalDateTime.now();
 }
}

// package com.vsl.CineWire.entities;

// import com.vsl.CineWire.entities.enums.UserRole;
// import jakarta.persistence.*;
// import lombok.AllArgsConstructor;
// import lombok.Getter;
// import lombok.NoArgsConstructor;
// import lombok.Setter;
//
// import java.time.LocalDateTime;
//
// @Entity
// @Table(
// name = "users",
// uniqueConstraints = {
// @UniqueConstraint(columnNames = "email"),
// @UniqueConstraint(columnNames = "username")
// }
// )
// @Getter
// @Setter
// @NoArgsConstructor
// @AllArgsConstructor
// public class User {
// @Id
// @GeneratedValue(strategy = GenerationType.IDENTITY)
// @Column(name = "id")
// private Long id;
//
// @Column(name = "email", nullable = false, length = 255)
// private String email;
//
// @Column(name = "username", nullable = false, length = 100)
// private String username;
//
// @Column(name = "password", nullable = false, length = 255)
// private String password;
//
// @Enumerated(EnumType.STRING)
// @Column(name = "role", nullable = false, length = 20)
// private UserRole role;
//
// @Column(name = "verified", nullable = false)
// private boolean verified = false;
//
// @Column(name = "created_at", nullable = false)
// private LocalDateTime createdAt;
//
// @PrePersist
// void onCreate() {
// this.createdAt = LocalDateTime.now();
// }
// }
