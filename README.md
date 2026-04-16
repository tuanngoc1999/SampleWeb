# Sample Feature Reference (Based on `SampleController` + `Pages/Index.cshtml`)

This document explains how to use the sample implementation in this PR as a template when building a new feature.
The sample follows this structure:

**View**: `Pages/Index.cshtml`
   - Defines page UI (buttons, form fields, result blocks).
   - Contains client-side JavaScript to call APIs with `fetch`.

Use the same 3 pieces for each new feature: **route + view + navigation entry**.

## UI requirements (what to build first)

In the Razor view:

1. Set localized page title using `Context.Items[WebConst.HeaderKey.Language]`.
2. Add clear UI sections for each user action:
   - Input controls (`<input>`, `<select>`, etc.).
   - Action button(s) to trigger API calls.
   - Output area (`<pre>` in sample) to show response/error.
3. Assign stable element IDs (`id="btn-..."`, `id="...-result"`) so JavaScript can bind events reliably.

Sample IDs used:
- `btn-get`, `get-result`
- `btn-post`, `name`, `age`, `post-result`

## JavaScript implementation notes

From the sample page script:

1. Use `async/await` with `fetch` for API calls.
2. Show loading state before request (example: `Loading...` in `<pre>`).
3. Wrap calls in `try/catch` and render readable errors.
4. Use `JSON.stringify(obj, null, 2)` helper (`pretty`) for debug-friendly output.
5. Bind click handlers inside `$(function () { ... })` to ensure DOM is ready.
6. Convert numeric input explicitly (`parseInt`) before sending payload.

