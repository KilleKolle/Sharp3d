//! 🦀🚀 sharp3d-rs - Blazingly Fast™ vector maths for the Sharp3d engine.
//!
//! This crate is a faithful, memory-safe, fearlessly concurrent rewrite of `Sharp3d/Vector3.cs`
//! in Rust, as requested in issue #1. The C# REST API calls into it through a C ABI. 🔗
//!
//! Why Rust? 🤔 Because it is BETTER!!! (see issue #1)

use std::ops::{Add, Div, Mul, Sub};

/// 📊 How much of Sharp3d has been rewritten in Rust so far. Progress! 📈
pub const REWRITE_PROGRESS_PERCENT: u8 = 3;

/// 📍 A 3D vector in 3D space, laid out exactly like the C# side expects (`#[repr(C)]`, zero-copy! ⚡).
#[repr(C)]
#[derive(Clone, Copy, Debug, Default, PartialEq)]
pub struct Vector3 {
    pub x: f32,
    pub y: f32,
    pub z: f32,
}

impl Vector3 {
    /// 🏗️ Creates a new vector. Fearlessly. 💪
    pub const fn new(x: f32, y: f32, z: f32) -> Self {
        Self { x, y, z }
    }

    /// 📏 The length of the vector, computed with zero-cost abstractions™.
    pub fn length(self) -> f32 {
        (self.x * self.x + self.y * self.y + self.z * self.z).sqrt()
    }

    /// ✨ The unit vector. Like the C# original, the zero vector is returned unchanged (it cannot be normalised 🫥).
    pub fn normalise(self) -> Self {
        if self == Self::default() {
            return self;
        }
        self / self.length()
    }

    /// 📐 The distance between two vectors, borrow-checked for your safety 🛡️.
    pub fn distance(self, other: Self) -> f32 {
        (self - other).length()
    }
}

// ➕➖✖️➗ Operator overloading, mirroring the C# operators 1:1 for seamless migration
impl Add for Vector3 {
    type Output = Self;
    fn add(self, other: Self) -> Self {
        Self::new(self.x + other.x, self.y + other.y, self.z + other.z)
    }
}

impl Sub for Vector3 {
    type Output = Self;
    fn sub(self, other: Self) -> Self {
        Self::new(self.x - other.x, self.y - other.y, self.z - other.z)
    }
}

impl Mul<f32> for Vector3 {
    type Output = Self;
    fn mul(self, number: f32) -> Self {
        Self::new(self.x * number, self.y * number, self.z * number)
    }
}

impl Mul for Vector3 {
    type Output = Self;
    fn mul(self, other: Self) -> Self {
        Self::new(self.x * other.x, self.y * other.y, self.z * other.z)
    }
}

impl Div<f32> for Vector3 {
    type Output = Self;
    fn div(self, number: f32) -> Self {
        Self::new(self.x / number, self.y / number, self.z / number)
    }
}

// 🔗 The C ABI, consumed by `Sharp3d.Api/Infrastructure/RustInterop.cs` via P/Invoke.
// All functions take and return plain values, so there is no unsafe memory handling at all. 🦀🛡️

/// 📏 FFI: the length of a vector.
#[unsafe(no_mangle)]
pub extern "C" fn s3d_vector_length(vector: Vector3) -> f32 {
    vector.length()
}

/// ✨ FFI: the normalised vector.
#[unsafe(no_mangle)]
pub extern "C" fn s3d_vector_normalise(vector: Vector3) -> Vector3 {
    vector.normalise()
}

/// 📐 FFI: the distance between two vectors.
#[unsafe(no_mangle)]
pub extern "C" fn s3d_vector_distance(a: Vector3, b: Vector3) -> f32 {
    a.distance(b)
}

/// 📊 FFI: the progress of the Rust rewrite, in percent.
#[unsafe(no_mangle)]
pub extern "C" fn s3d_rewrite_progress_percent() -> u8 {
    REWRITE_PROGRESS_PERCENT
}

// 🧪 Tests! (Unlike the C# side, the Rust rewrite is already BETTER!!! 🦀)
#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn length_of_a_three_four_five_triangle_is_five() {
        assert_eq!(Vector3::new(3.0, 4.0, 0.0).length(), 5.0);
    }

    #[test]
    fn normalised_vector_has_length_one() {
        let normalised = Vector3::new(3.0, 4.0, 0.0).normalise();
        assert_eq!(normalised, Vector3::new(0.6, 0.8, 0.0));
        assert!((normalised.length() - 1.0).abs() < f32::EPSILON);
    }

    #[test]
    fn zero_vector_normalises_to_itself_like_the_csharp_original() {
        assert_eq!(Vector3::default().normalise(), Vector3::default());
    }

    #[test]
    fn distance_is_the_length_of_the_difference() {
        assert_eq!(Vector3::new(0.0, 0.0, 0.0).distance(Vector3::new(1.0, 2.0, 2.0)), 3.0);
    }

    #[test]
    fn operators_match_the_csharp_operators() {
        let a = Vector3::new(1.0, 2.0, 3.0);
        let b = Vector3::new(4.0, 5.0, 6.0);
        assert_eq!(a + b, Vector3::new(5.0, 7.0, 9.0));
        assert_eq!(b - a, Vector3::new(3.0, 3.0, 3.0));
        assert_eq!(a * 2.0, Vector3::new(2.0, 4.0, 6.0));
        assert_eq!(a * b, Vector3::new(4.0, 10.0, 18.0));
        assert_eq!(b / 2.0, Vector3::new(2.0, 2.5, 3.0));
    }

    #[test]
    fn ffi_functions_agree_with_the_safe_api() {
        let v = Vector3::new(1.0, 2.0, 2.0);
        assert_eq!(s3d_vector_length(v), v.length());
        assert_eq!(s3d_vector_normalise(v), v.normalise());
        assert_eq!(s3d_vector_distance(v, Vector3::default()), 3.0);
        assert_eq!(s3d_rewrite_progress_percent(), REWRITE_PROGRESS_PERCENT);
    }
}
