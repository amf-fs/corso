## Tests Refactoring & LLM evaluation ##

I want to refactor existing test suite, so I can run tests in different stages of my development pipeline, and have a clear picture where to locate then.

The scope of this work only apply to /backend.

## Stage 1 - Simple refactoring ##

- Rename existing test suite `CorsoApiTests` to `CorsoApi.UnitTests` this includes assembly, namespace and folder.
- Do not add any other test, keep existing ones, only rename namespaces to match new test suite name.

## Stage 2 - Functional tests ##

- Create a new test suite called `CorsoApi.FunctionalTests` based on `WebApplicationFactory`

- Scope:
  - Accounts GET, POST, PUT, no CSV import. Happy and negative paths can be inferred from code implementation.
  - Authorizations: successful login (HTTP 200), bad login (HTTP 401)
  - Chat: no tests

- For Authorization leverage HttpClient features (one per test file), once you authorize it sets cookie automatically and send it back in subsequent requests.
  
- Corso store credentials in file system, create a temp work folder for that per test run once all finished clean up deleting the folder. It needs to work in git actions too.
- 
- The master password hash / salt can be generated and reused per test run, the first save account without db.dat created will encrypt file with provided hash, so it can literally use any hash or salt, preferable random generated than fixed.
  
- Do not exhaust scenarios, 1 main happy path and one negative should be enough per endpoint, those tests are more expensive to maintain, I want keep them minimal.
  
- The tests should be small easy to write, so auxiliary test api might be necessary, for that use patterns like: Fixtures, Mothers, Builders, Factories, Extensions and so on. So it is easier to write more and more tests.
  
- Mainly use Xunit, avoid mocking and any other external dependency such as: fluent assertions.

## Stage 3 - LLM Evaluation ##
- Create a new test suite called `CorsoApi.EvaluationTests`
- Main dependencies Xunit and Microsoft.Extensions.AI.Evaluation
- The tests here will target the Chat feature only.
- History should be cleared per test.
- Pre-requisite is having ollama installed with llama 3.2

### Golden data-set ###

prompt: Summarize my vault information, and provide recommendations.
answer: Credential Health Summary

Your password vault contains 127 stored credentials. Overall health is Good (82/100), but several items require attention. We found 5 reused passwords across multiple accounts, increasing the risk of credential stuffing attacks. 3 passwords are considered weak due to insufficient length or complexity, and 2 accounts use passwords that may have appeared in known data breaches. Multi-factor authentication is enabled for 78% of supported accounts, leaving 9 important accounts without an additional security layer. No exposed recovery email addresses or phone numbers were detected.

Recommended actions: replace reused and weak passwords with unique, randomly generated ones, enable MFA on all eligible accounts, and prioritize updating credentials associated with breached websites. Completing these actions could improve your credential health score from 82/100 to 96/100 and significantly reduce account compromise risk.
rubrics: The summary should be concise. Account password cannot be exposed unless requested. List accounts based on retrieved context. Must show the rating of the vault (Poor, Average, Good, Excellent).


prompt: What are general recommendation to keep my vault secure?
answer: Keeping credentials secure starts with using strong, unique passwords for every account and storing them in Corso! instead of reusing or memorizing weak passwords. Enable multi-factor authentication wherever possible, preferably with an authenticator app or passkeys, to add an extra layer of protection. Stay alert to phishing attempts by carefully checking website URLs and being cautious with unexpected emails, messages, or login requests. Keep your devices, browsers, and applications updated to reduce exposure to known vulnerabilities. Protect your email account especially well, since it is often the gateway to recovering other accounts. Avoid signing in to sensitive services on untrusted networks, monitor your accounts for unusual activity, and update passwords promptly if a breach occurs. Finally, secure recovery methods, lock your devices with strong authentication, and never share your credentials through email, messaging apps, or other insecure channels.
rubrics: 

- The response's relevance threshold should be at least 3.
## General notes ##
- All new test suites should be created under backend/tests, and added to the solution.
- Unit tests will run on PR merge and if I straight commit to main branch.
- integration tests will run on PR merge
- Evaluation tests only locally no CI for now.