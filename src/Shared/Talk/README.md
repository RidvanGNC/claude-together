# src/Shared/Talk

Feelings in bubbles (logic only, compiled by the tests): `Emote` (25 feelings shown as small pictures, no words; `Emotes` says which way each leans and what shape of bubble it gets, and holds the switch `Emotes.Enabled`), `Mood` (how somebody feels: three habits from their number, a feeling that sinks back, what an event leaves them with), `Chatter` (lets the people of one place talk: pairs near each other start, take turns, end when one leaves; `IChatty` is what a person of any place must offer) and `Talk` (how a talk begins and what is answered to what: bad news is never met with a laugh).

Drawing is in `src/Shared/Gfx/EmoteArt.cs`. Each place keeps its own `Chatter` and makes its people `IChatty` (the office workers, the people of a room, the walkers of the street). Nothing here reads or shows what a chat is about.
