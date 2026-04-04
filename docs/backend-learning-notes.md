# Backend Engineering Learning Notes

## Project Goal

Build a multi-tenant Work Management API to learn:

- Backend architecture thinking
- Domain vs Application separation
- Data modeling with rules
- State transitions
- Authorization handling
- Clean layering
- Middleware usage

This project is not about features.  
It is about learning how to think like a backend owner.

---

# 1. Core Mental Model

Request Flow:

Client → API → Application → Domain → Database → Response

Layer responsibilities:

- API: Receives HTTP request
- Application: Orchestrates use case and checks permissions
- Domain: Protects business rules and data correctness
- Database: Persists state

---

# 2. Domain vs Application

## Domain = Protects Data Rules

Domain contains:

- Invariants (what must always be true)
- State transition rules
- Internal data validation

Domain does NOT:

- Check user roles
- Access HttpContext
- Query database
- Know about JWT

### Domain Examples

- Task cannot be marked Done twice
- Project name cannot be empty
- Archived project cannot be modified
- Due date cannot be in the past (at creation time)

If someone bypasses the API, these rules must still hold.

---

## Application = Orchestrates the Use Case

Application contains:

- Permission checks
- Database queries
- Uniqueness checks
- Calling domain methods
- Saving changes

### Application Examples

- Only Admin can create project
- Only assigned user can mark task as Done
- Project name must be unique within tenant
- Tenant-based filtering

Application decides:
"Is this user allowed to perform this action?"

---

# 3. Rule Classification

## 1. Invariants (Domain)

Must never be violated.

Examples:
- Task must belong to a project
- Project must belong to a tenant
- Name cannot be empty

---

## 2. State Transition Rules (Domain)

Define allowed changes.

Example:
Open → InProgress → Done

Disallowed:
Done → Open (if business rule says so)

---

## 3. Authorization Rules (Application)

Depend on who is making the request.

Examples:
- Only Admin can archive project
- Only project members can view tasks

---

## 4. Consistency Rules (Mostly Domain)

Protect system integrity.

Example:
- Cannot delete project with active tasks

---

# 4. Middleware

Middleware is code that runs before and/or after controllers.

Request Flow:

Client → Middleware → Controller → Middleware → Response

Used for:

- Logging
- Global exception handling
- Authentication
- Tenant resolution

Middleware is NOT for business logic.

Good examples:
- Request logging
- Exception handling
- Adding correlation ID

Bad examples:
- Creating project
- Validating task state

---

# 5. Project Domain Overview

Entities:

- Tenant
- User
- Project
- Task
- Comment

Relationships:

- Tenant has Users
- Tenant has Projects
- Project has Tasks
- Task has Comments

---

# 6. Example Rule Breakdown (Concrete Thinking)

Feature: Mark Task as Done

Request:
POST /tasks/{id}/mark-done

Application:
- Check user permission
- Load task from database

Domain:
- Ensure task is not already Done
- Change status to Done

Database:
- Save

---

# 7. How to Think Before Writing Code

For every feature, ask:

1. What must never happen?
2. What state transitions are allowed?
3. Who is allowed to perform this action?
4. Does this rule depend on external data?
5. If API changes tomorrow, should this rule still exist?

If rule protects data integrity → Domain  
If rule depends on user/request → Application  

---

# 8. Common Mistakes to Avoid

- Putting all logic in controllers
- Putting all validation in Application
- Letting EF Core drive design
- Starting with database tables first
- Mixing permission checks with entity state logic

---

# 9. Development Order Strategy

1. Define domain rules first
2. Implement domain entities
3. Implement Application use case
4. Then connect to database
5. Then add middleware
6. Then optimize

Never start with database schema.

---

# 10. Long-Term Goal

Move from:
"I build endpoints"

To:
"I design and protect backend systems"

This project is practice for architectural thinking, not CRUD practice.