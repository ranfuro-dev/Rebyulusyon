# Rebyulusyon — Student Press

## Direction

Rebyulusyon reads like a Filipino campus publication built for everyday study. The Student Press direction turns reviewer discovery into a front page: a clear masthead, editorial headings, useful subject labels, and student-created reviewer stories. Studying stays the primary action.

The selected direction is based on the HTML preview at .impeccable/mocks/decision/model-pick.html. Carry its first-viewport composition into the live public pages, then carry its type, color, spacing, and print rules into the dashboard and study flow.

## Brand mark

Use the custom page-and-bookmark emblem in wwwroot/favicon.svg. The sheet represents the student's own study material; the yellow index tab suggests organized subjects; a restrained red registration mark ties into the Philippine flag palette. Pair it with the wordmark “Rebyulusyon” and the existing tagline, “Rebyu. Tandaan. Pumasa.”

## Palette

- **Ink blue:** #173F8A for primary actions, navigation, and strong structure.
- **Print red:** #B8323B for selected states, small highlights, and editorial rules.
- **Paper yellow:** #F2C94C for subject emphasis and one clear secondary accent.
- **Paper:** #FBF7ED for the light page background.
- **Surface:** #FFFDF7 for readable content areas.
- **Ink:** #17213B for headings and body text.
- **Muted ink:** #505B70 for secondary copy; retain accessible contrast.
- **Line:** #D9D2C3 for quiet separators.

Do not introduce green as a brand color. Keep the blue, red, and yellow recognizable as accents, not as competing full-page fills.

## Typography

- **Display and editorial headings:** Source Serif 4, 600–700.
- **Body and controls:** DM Sans, 400–700.
- **Headlines:** tight but readable; constrain line length to about 10–16 words.
- **Labels:** small, bold, uppercase with restrained tracking; reserve for navigation and metadata, not as a second headline.

## Composition

- Public pages use a warm paper ground, a three-color masthead rule, and generous editorial columns.
- The homepage leads with the learner's next action and an explicitly illustrative reviewer example; do not show fabricated progress statistics.
- Explore Reviewers presents real reviewer content with subject, creator, card count, and a direct open action.
- Signed-in pages retain the sidebar and routes but read like a learner's study desk: a compact progress ledger, clear reviewer lists, and paper-like working surfaces.
- The study card is the main artifact: calm front, blue answer side, visible progress, and unobstructed controls.
- Use thin editorial rules selectively. Avoid generic floating card grids, gradients, glass, and harsh block shadows.

## Interaction and accessibility

- Keep current links, authentication, validation, search, subject filters, visibility controls, progress handlers, and flashcard interactions intact.
- Use semantic buttons and links, visible keyboard focus, readable color contrast, and reduced-motion support.
- At 760px, collapse editorial columns and dashboard panels to one column; at 520px, keep controls and study actions comfortably tappable.
- Preserve the existing dark-mode preference with paper-like dark surfaces and the same red, blue, and yellow accents.

## Implementation

The shared stylesheet is wwwroot/css/student-press.css, loaded after page-specific and dark-mode CSS in both Razor layouts. Route-specific styling stays in the existing files in wwwroot/css/.
