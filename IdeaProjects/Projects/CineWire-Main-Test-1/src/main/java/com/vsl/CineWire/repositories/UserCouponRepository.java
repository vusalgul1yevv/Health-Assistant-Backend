package com.vsl.CineWire.repositories;

import com.vsl.CineWire.entities.UserCoupon;
import org.springframework.data.jpa.repository.JpaRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public interface UserCouponRepository extends JpaRepository<UserCoupon, Long> {

    // List<UserCoupon> findByUserId(Long userId);

    // List<UserCoupon> findByUserIdAndUsedFalse(Long userId);

    // List<UserCoupon> findByUserIdAndUsedTrue(Long userId);
}
