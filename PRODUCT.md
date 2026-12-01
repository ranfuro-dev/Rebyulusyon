# Product

<!-- impeccable:product-schema 1 -->

## Platform

web

## Users

Filipino students who want to create, organize, discover, and study flashcard reviewers.

## Product Purpose

Rebyulusyon lets students create subject-organized flashcard reviewers, study them with active recall, and track their learning progress. Success means making it straightforward to build a useful reviewer and return to studying consistently.

## Positioning

Student-created reviewers are organized by subject, can be kept private or shared publicly, and connect to an individual learner's study history and progress.

## Operating Context

Students use the web app on desktop and mobile. Signed-in students manage subjects and reviewers, study flashcards, and review progress from a personal dashboard. Visitors can browse public reviewers.

## Capabilities and Constraints

- ASP.NET Core Razor Pages on .NET 10, using C#, ASP.NET Core Identity, Entity Framework Core, and PostgreSQL.
- Users can create subjects, reviewers, and flashcards; choose public or private reviewer visibility; browse public reviewers; and manage their own study progress and preferences.
- The app is deployed with Docker on Render and uses Supabase-hosted PostgreSQL.
- Preserve working routes, forms, authentication, validation, study tracking, accessibility, and responsive behavior while changing the visual design.

## Brand Commitments

- Product name: Rebyulusyon.
- Audience: Filipino students.
- The user wants a new, distinctive logo and a red, blue, and yellow palette; do not introduce green as a brand color.
- The user wants Filipino campus and editorial cues in the visual character.

## Evidence on Hand

- Existing public pages, authenticated app pages, and working study flows in the repository.
- Existing brand and product assets in `wwwroot/`, including flashcard illustrations and a social preview image.
- No customer testimonials, usage metrics, or third-party endorsements have been provided; do not invent them.

## Product Principles

- Make creating and studying a reviewer feel direct and understandable.
- Keep the learner's study data and private reviewers scoped to their account.
- Show progress as a useful reflection of study activity, not as decoration.
- Keep public discovery useful without exposing private reviewer content.
