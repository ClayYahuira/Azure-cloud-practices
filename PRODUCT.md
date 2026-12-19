# Product - Real Friends Social Network

## Idea

A social network where you can only add people you have met in person. Adding a
friend requires a shared selfie plus a device proximity check, so the graph is
made of real, face to face relationships instead of random online adds.

The app records real life encounters. Each time two or more friends meet, they
post a photo and the meeting is counted. Over time this builds a history of who
you actually know and how often you have met. People can also create meetups and
discover public meetups by city, so travelers can find plans in a place they are
about to visit.

## Core differentiator

Friendship is earned in person and verified. No follower counts, no adding
strangers. A small, real circle.

## MVP use cases (in order of importance)

1. Account. A person can sign up and sign in.
2. Verified friend add. Two people add each other by taking a shared selfie and
   passing a device proximity check. This creates a friendship.
3. Log an encounter. Friends record a meeting (participants, date, city, photo).
   The encounter counter for that friendship increases.
4. Friends and profile. A person can see their friends list and a basic profile.
5. Create a meetup. A person creates a plan (title, city, date, place) and invites
   friends.
6. Discover meetups. Anyone can browse public meetups filtered by city and date,
   and RSVP. This lets a traveler find plans in a city they will visit.

## Non-MVP use cases (in order of importance)

1. Friends map. See on a map where your real friends are, and get a heads up when
   a friend you have met is in a city you are visiting.
2. Friendship levels. Encounter counts unlock tiers (for example friend, close
   friend, legend), gamifying real meetings.
3. Growing the circle. Reunions where you invite friends of friends. After meeting
   in person, they become verified friends too.
4. Travel overlap. Mark the cities and dates of a trip. The app surfaces overlaps
   with other people's trips so you can plan to meet.
5. Notifications. Alerts for a friend nearby, meetup invites, and reminders.
6. Content and safety moderation. Automatic checks on uploaded photos.
7. Memory recap (north-star). After a meetup, the app auto-generates a highlight
   video from the photos and clips, with music and the best moments, shown back to
   the group as a keepsake.
8. Re-meet recommendations. Suggest people you are likely to want to see again.

## Domain model (first slice)

- User: id, name, home city, profile photo.
- Friendship: userA, userB, firstEncounterDate, encounterCount.
- Encounter: participants, date, city or coordinates, photoUrl.
- Meetup: title, city, date, place, creator, visibility (public or private), invitees.
