# LocalBuka Assessment Reflection

## 1. Overall approach and key decisions

I divided the backend into Domain, Application, Infrastructure, and API projects. This keeps restaurant and review rules separate from HTTP and database concerns. I used ASP.NET Core, Entity Framework Core, SQLite, and ASP.NET Core validation because they allowed a complete local implementation within the time limit.

EF Core provides the restaurant search and filter query, while the API exposes typed DTOs and RFC problem responses. I used page-based pagination with deterministic ID tie-breaking rather than cursor pagination because the assessment dataset is small and page-based navigation is easier to explain and test. Each list query counts the matching rows and then applies sorting, skipping, and taking a page.

On the frontend, I used Expo, React Native, and TypeScript. I separated API access, authentication state, custom hooks, screens, and reusable components. `useDebounce` delays search for 300 ms, `useRestaurants` owns paginated loading and request cancellation, and `RestaurantList` uses React Native `FlatList` for virtualized rendering and infinite scrolling. Filter options appear in a modal, while selected values are removable chips.

JWT authentication is used for protected review requests. Expo Secure Store persists the token locally; Axios attaches it to protected API requests. The detail screen includes its own review form and preserves the draft when a submission fails.

## 2. Behaviour at 50, one million restaurants, and 100,000 daily users

For the current 50 restaurants, SQLite is appropriate and combined filters are evaluated using indexed-equivalent simple queries and in-memory sample data. Page-based pagination prevents the app from loading the full result set.

At one million restaurants, SQLite would become less suitable for concurrent writes and broad text search. I would first migrate to PostgreSQL, add indexes for rating, delivery time, price tier, and likely relationship indexes for cuisines and dietary options, and add full-text search or a dedicated search service. Cuisines and dietary options would remain normalized or be represented with efficient join structures. I would replace offset-heavy pagination with cursor pagination and stable sort keys for frequently changing or deep result sets. Common search results and restaurant details would be cached.

At 100,000 daily users, I would run stateless API instances behind a load balancer, use database connection pooling, rate limiting, and monitoring, and scale individual bottleneck layers independently. Search and review-write load should be measured before adding queues or other complexity. The app would keep a bounded cache, avoid duplicate or stale requests, show the existing loading/error states, and request smaller payloads.

My first production change would be database and search indexing, followed by cursor pagination. These address result quality and query latency before broader infrastructure changes.

## 3. Security risks considered

Passwords are not stored in plain text. The `PasswordService` generates a random salt and hashes passwords using PBKDF2-SHA256. Registration and login validate email and password input, and login failures use a non-specific invalid credentials response.

The API validates query and review inputs. Invalid price tiers, missing restaurants, invalid review ratings, empty comments, and invalid authentication receive appropriate 400, 404, or 401 responses. Review submission requires `[Authorize]`, and the submitted review is tied to the JWT `sub` claim. The app also validates review rating/comment and login form values before calling the API.

JWT signing keys are read from configuration rather than source code. Environment files and local databases are ignored by Git. Before production, I would tighten CORS to known origins, add refresh token rotation and shorter access-token lifetimes, enforce stronger password rules and account/rate-limit controls, and add review spam prevention. I would also add moderation or duplicate-submission detection, audit logs, HTTPS, dependency updates, and security monitoring.

The backend currently reports package advisories during restore for `Microsoft.Bcl.Cryptography` and `Microsoft.OpenApi`. Dependency remediation would be part of the production readiness pass.

## 4. Trade-offs and future improvements

SQLite and page-based pagination were the main trade-offs: they minimized setup while remaining understandable and testable. The deterministic 50-restaurants seed is realistic sample data, not a production dataset. Review listing is fixed at 20 items per page, and JWTs currently have a simple 2-hour lifespan. The implementation does not deploy an app or API, support offline caching, or sort by device distance.

With more time, I would add end-to-end mobile tests and stronger database migration/concurrency tests, add accessibility labels and contrast checks, and add screenshots or a 2–3 minute recording to the README. I would add refresh tokens, cursor pagination, rate limiting, spam controls, dependency remediation, API deployment, and performance monitoring.

## 5. Cross-layer debugging experience

I encountered a browser-specific failure when the Expo web client called the API. Native requests and the API endpoint appeared valid, but the browser blocked the request before the API could handle it. I traced the Axios request and response status, then inspected API startup middleware and found that no CORS policy was configured. I added a development CORS policy allowing the Expo web origin, headers, and methods, and verified the browser request and API response. The cause was not a search or DTO bug; it was missing cross-origin middleware.

## 6. AI tool assistance

I used AI tools to accelerate project like the frontend , check the assessment requirements, review frontend/backend contracts, draft tests, and improve documentation. I reviewed the generated code, ran the backend unit/integration suites and mobile type-check/Jest tests, and made the final architecture and implementation decisions myself. I can explain the data model, authentication flow, combined filters, pagination, review validation, error handling, test coverage, and scaling choices in this submission.

## Required submission features verified

The following is a requirement-focused summary of the implementation:

- **Backend:** ASP.NET Core API with EF Core/SQLite, 50 realistic seeded restaurants, combined search/filter/sort, page pagination, and restaurant detail lookup.
- **Input and errors:** Search/filter validation, 400 responses for invalid input, 404 responses for missing restaurants, and 401 responses for invalid protected review requests.
- **Frontend:** Expo/React Native/TypeScript discovery screen connected to the real API, 300 ms search debounce, filter modal, removable chips, clear-all, sort controls, `FlatList`, infinite scroll, pull-to-refresh, loading/empty/error/retry states.
- **Accounts:** Registration, login, hashed passwords, secure token storage, and JWT identification.
- **Reviews:** Authenticated review submission, 1–5 rating and 1–1000 character comment validation, tied to the authenticated user, detail-screen list, frontend validation, and clean network/expired-session failures.
- **Testing:** Backend unit/integration coverage and mobile Jest/type-check coverage.
- **Documentation:** Repository README, setup steps, API examples, test commands, and this written reflection.

## Additional features not explicitly required

- **Swagger/OpenAPI UI:** Added in Development mode at `/swagger` so I can inspect and consume the API during testing. Swagger is supporting developer documentation, not the application's sole test mechanism.
- **JWT bearer authentication:** A bearer token is required for review submission and is used by the mobile app.
- **Swagger is also used as an endpoint testing tool:** It supplements curl and the automated tests for testing authorization headers and request/response bodies.
- **Clean architecture:** Separate Domain, Application, Infrastructure, and API projects.
- **Problem responses:** Centralized exception-to-RFC problem-response handling.
- **CORS for Expo web:** A development CORS policy was added to support browser testing.
- **Expo Secure Store:** Used to persist the login session rather than storing authentication state only in memory.
- **React Native web fallback:** The project remains usable in a mobile-friendly browser.
- **Landing, navigation, and account screens:** Added to make authentication and restaurant discovery usable as a complete app flow.
- **Review draft preservation:** The detail screen preserves text and selected rating after failures.


