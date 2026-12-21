
"use client";

import React, { useState } from "react";
import {
  submitFeedback,
  UserFeedbackRequest,
} from "./FeedbackService";
import "./feedback.css";
import { ArrowLeft, Link } from "lucide-react";

const roles = [
  { value: "Parent", emoji: "👨‍👩‍👧", title: "Parent" },
  { value: "Teacher", emoji: "👩‍🏫", title: "Teacher" },
  { value: "Student", emoji: "🧒", title: "Student" },
  { value: "Other", emoji: "🌟", title: "Other" },
];

const categories = [
  { value: "Overall Website", emoji: "🌈", title: "Overall Website" },
  { value: "Worksheets", emoji: "📝", title: "Worksheets" },
  { value: "Question Quality", emoji: "🧠", title: "Question Quality" },
  { value: "Brain Challenges", emoji: "🧩", title: "Brain Challenges" },
  { value: "Website Design", emoji: "🎨", title: "Website Design" },
  { value: "Other", emoji: "💡", title: "Something Else" },
];

const ratingLabels = [
  "Not good",
  "Could be better",
  "It's okay",
  "Really good!",
  "Amazing!",
];

export default function FeedbackPage() {
  const [name, setName] = useState("");
  const [email, setEmail] = useState("");
  const [role, setRole] = useState("Parent");
  const [rating, setRating] = useState(5);
  const [category, setCategory] = useState("Overall Website");
  const [message, setMessage] = useState("");

  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");
  const [success, setSuccess] = useState(false);

  const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    setError("");

    if (!name.trim() || !email.trim() || !message.trim()) {
      setError("Please fill in all the required fields.");
      return;
    }

    if (message.trim().length < 5) {
      setError("Please write at least 5 characters in your feedback.");
      return;
    }

    const feedback: UserFeedbackRequest = {
      name: name.trim(),
      email: email.trim(),
      userRole: role,
      rating,
      feedbackCategory: category,
      message: message.trim(),
    };

    try {
      setLoading(true);
      await submitFeedback(feedback);
      setSuccess(true);
    } catch (err) {
      setError(
        err instanceof Error
          ? err.message
          : "Something went wrong. Please try again."
      );
    } finally {
      setLoading(false);
    }
  };

  const resetForm = () => {
    setName("");
    setEmail("");
    setRole("Parent");
    setRating(5);
    setCategory("Overall Website");
    setMessage("");
    setError("");
    setSuccess(false);
  };
  
  if (success) {
    return (
      <main className="ls-feedback-page">
        <div className="ls-feedback-success">
          <div className="ls-feedback-success-confetti">🎉 ✨ 🎊</div>

          <div className="ls-feedback-success-icon">💌</div>

          <span className="ls-feedback-eyebrow">
            MESSAGE RECEIVED!
          </span>

          <h1>
            You're <span>Awesome!</span>
          </h1>

          <p>
            Thank you for sharing your thoughts with LearnSpark.
            Your feedback helps us make learning more fun for everyone!
          </p>

          <div className="ls-feedback-success-note">
            <span>⭐</span>
            <span>Your feedback has been submitted successfully.</span>
          </div>

          <button
            type="button"
            className="ls-feedback-submit"
            onClick={resetForm}
          >
            Send Another Feedback <span>🚀</span>
          </button>
        </div>
      </main>
    );
  }

  return (
    <main className="ls-feedback-page">
       <Link href="/" className="catpage__back">
              <ArrowLeft size={16} />
              <span>Back to Home</span>
            </Link>
      <div className="ls-feedback-decoration ls-feedback-decoration-one">
        ✨
      </div>
      <div className="ls-feedback-decoration ls-feedback-decoration-two">
        ⭐
      </div>
      <div className="ls-feedback-decoration ls-feedback-decoration-three">
        🎈
      </div>
      <div className="ls-feedback-decoration ls-feedback-decoration-four">
        🌈
      </div>
       
      <section className="ls-feedback-hero">
        <div className="ls-feedback-hero-content">
          <div className="ls-feedback-eyebrow">
            <span>💛</span> YOUR VOICE MATTERS
          </div>

          <h1>
            Let's Make
            <br />
            Learning More <span>Magical!</span>
          </h1>

          <p>
            Have an idea, suggestion, or something you loved?
            We are all ears! Tell us what you think about LearnSpark.
          </p>

          <div className="ls-feedback-hero-tags">
            <span>🎨 Creative ideas</span>
            <span>💡 Great suggestions</span>
            <span>⭐ Honest reviews</span>
          </div>
        </div>

        <div className="ls-feedback-mascot">
          <div className="ls-feedback-mascot-sparkle sparkle-one">✦</div>
          <div className="ls-feedback-mascot-sparkle sparkle-two">✧</div>
          <div className="ls-feedback-mascot-face">
            <div className="ls-feedback-mascot-eyes">
              <span />
              <span />
            </div>
            <div className="ls-feedback-mascot-smile" />
            <div className="ls-feedback-mascot-cheek cheek-left" />
            <div className="ls-feedback-mascot-cheek cheek-right" />
          </div>
          <div className="ls-feedback-mascot-caption">
            Hi there, friend! 👋
          </div>
        </div>
      </section>

      <section className="ls-feedback-content">
        <div className="ls-feedback-form-heading">
          <span className="ls-feedback-heading-icon">💌</span>
          <div>
            <h2>Share Your Experience</h2>
            <p>A little feedback can make a big difference!</p>
          </div>
        </div>

        <form
          className="ls-feedback-form"
          onSubmit={handleSubmit}
        >
          <div className="ls-feedback-section-title">
            <span>01</span>
            <div>
              <h3>First, let's meet you!</h3>
              <p>Tell us a little about yourself.</p>
            </div>
          </div>

          <div className="ls-feedback-input-grid">
            <div className="ls-feedback-field">
              <label htmlFor="feedback-name">
                Your Name <span>*</span>
              </label>
              <input
                id="feedback-name"
                type="text"
                placeholder="e.g. Priya Patel"
                value={name}
                onChange={(e) => setName(e.target.value)}
                maxLength={100}
                required
              />
            </div>

            <div className="ls-feedback-field">
              <label htmlFor="feedback-email">
                Email Address <span>*</span>
              </label>
              <input
                id="feedback-email"
                type="email"
                placeholder="you@example.com"
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                maxLength={150}
                required
              />
            </div>
          </div>

          <div className="ls-feedback-field">
            <label>Which best describes you?</label>
            <div className="ls-feedback-role-grid">
              {roles.map((item) => (
                <button
                  type="button"
                  key={item.value}
                  className={`ls-feedback-role-card ${
                    role === item.value ? "active" : ""
                  }`}
                  onClick={() => setRole(item.value)}
                  aria-pressed={role === item.value}
                >
                  <span className="ls-feedback-role-emoji">
                    {item.emoji}
                  </span>
                  <span>{item.title}</span>
                  {role === item.value && (
                    <span className="ls-feedback-selected">✓</span>
                  )}
                </button>
              ))}
            </div>
          </div>

          <div className="ls-feedback-separator" />

          <div className="ls-feedback-section-title">
            <span>02</span>
            <div>
              <h3>How was your experience?</h3>
              <p>Give us a star rating. Be honest!</p>
            </div>
          </div>

          <div className="ls-feedback-rating-box">
            <div className="ls-feedback-stars">
              {[1, 2, 3, 4, 5].map((star) => (
                <button
                  key={star}
                  type="button"
                  className={`ls-feedback-star ${
                    star <= rating ? "active" : ""
                  }`}
                  onClick={() => setRating(star)}
                  aria-label={`Rate ${star} out of 5`}
                  aria-pressed={rating === star}
                >
                  ★
                </button>
              ))}
            </div>

            <div className="ls-feedback-rating-label">
              <span>{["😕", "😐", "🙂", "😄", "🤩"][rating - 1]}</span>
              <strong>{ratingLabels[rating - 1]}</strong>
            </div>
            <p>Your rating: {rating} out of 5 stars</p>
          </div>

          <div className="ls-feedback-separator" />

          <div className="ls-feedback-section-title">
            <span>03</span>
            <div>
              <h3>What would you like to talk about?</h3>
              <p>Choose the part of LearnSpark you want to review.</p>
            </div>
          </div>

          <div className="ls-feedback-category-grid">
            {categories.map((item) => (
              <button
                type="button"
                key={item.value}
                className={`ls-feedback-category-card ${
                  category === item.value ? "active" : ""
                }`}
                onClick={() => setCategory(item.value)}
                aria-pressed={category === item.value}
              >
                <span>{item.emoji}</span>
                <strong>{item.title}</strong>
                {category === item.value && (
                  <span className="ls-feedback-category-check">✓</span>
                )}
              </button>
            ))}
          </div>

          <div className="ls-feedback-separator" />

          <div className="ls-feedback-section-title">
            <span>04</span>
            <div>
              <h3>Your thoughts matter!</h3>
              <p>Tell us what you liked or what we can improve.</p>
            </div>
          </div>

          <div className="ls-feedback-field">
            <label htmlFor="feedback-message">
              Your Message <span>*</span>
            </label>
            <textarea
              id="feedback-message"
              rows={5}
              placeholder="I really enjoyed using LearnSpark because..."
              value={message}
              onChange={(e) => setMessage(e.target.value)}
              maxLength={2000}
              minLength={5}
              required
            />
            <div className="ls-feedback-character-count">
              {message.length}/2000 characters
            </div>
          </div>

          {error && (
            <div className="ls-feedback-error" role="alert">
              ⚠️ {error}
            </div>
          )}

          <div className="ls-feedback-submit-area">
            <div className="ls-feedback-privacy">
              🔒 Your feedback is sent securely to LearnSpark.
            </div>

            <button
              type="submit"
              className="ls-feedback-submit"
              disabled={loading}
            >
              {loading ? "Sending your feedback..." : "Send My Feedback"}
              <span>{loading ? "⏳" : "🚀"}</span>
            </button>
          </div>
        </form>
      </section>

      <section className="ls-feedback-bottom">
        <span>🌟</span>
        Every great idea starts with someone sharing it!
        <span>💛</span>
      </section>
    </main>
  );
}
