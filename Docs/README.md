```mermaid
classDiagram
direction TB

%% =========================
%% ENTITIES
%% =========================

class NewsArticle {
  Id
  Title
  Summary
  Content
  Url
  PublishedAt
}

class NewsSource {
  Id
  Name
  BaseUrl
  Type
  IsActive
}

class Category {
  Id
  Name
}

class ImportLog {
  Id
  StartedAt
  FinishedAt
  ImportedCount
  Status
}

NewsSource --> NewsArticle
Category --> NewsArticle
NewsSource --> ImportLog

%% =========================
%% REPOSITORIES
%% =========================

class INewsRepository {
  <<interface>>
  GetAll()
  GetById()
  Search()
  AddRange()
}

class INewsSourceRepository {
  <<interface>>
  GetActive()
  GetById()
}

class NewsRepository
class NewsSourceRepository

INewsRepository <|.. NewsRepository
INewsSourceRepository <|.. NewsSourceRepository

INewsRepository --> NewsArticle
INewsSourceRepository --> NewsSource

%% =========================
%% STRATEGY PATTERN
%% =========================

class INewsFetchStrategy {
  <<interface>>
  Fetch()
}

class RssNewsFetchStrategy
class ApiNewsFetchStrategy

INewsFetchStrategy <|.. RssNewsFetchStrategy
INewsFetchStrategy <|.. ApiNewsFetchStrategy

RssNewsFetchStrategy --> NewsSource
ApiNewsFetchStrategy --> NewsSource

%% =========================
%% FACTORY METHOD PATTERN
%% =========================

class INewsFetchStrategyFactory {
  <<interface>>
  Create()
}

class NewsFetchStrategyFactory

INewsFetchStrategyFactory <|.. NewsFetchStrategyFactory
NewsFetchStrategyFactory --> INewsFetchStrategy
NewsFetchStrategyFactory --> RssNewsFetchStrategy
NewsFetchStrategyFactory --> ApiNewsFetchStrategy

%% =========================
%% OBSERVER PATTERN
%% =========================

class INewsImportObserver {
  <<interface>>
  Update()
}

class NewsImportSubject {
  Attach()
  Detach()
  Notify()
}

class ImportLoggingObserver
class CacheObserver

INewsImportObserver <|.. ImportLoggingObserver
INewsImportObserver <|.. CacheObserver

NewsImportSubject o-- INewsImportObserver
NewsImportSubject --> NewsSource

ImportLoggingObserver --> ImportLog
CacheObserver --> NewsArticle

%% =========================
%% SERVICES
%% =========================

class INewsService {
  <<interface>>
  GetAll()
  GetById()
  Search()
}

class IImportService {
  <<interface>>
  ImportFromSource()
  ImportAll()
}

class NewsService
class ImportService

INewsService <|.. NewsService
IImportService <|.. ImportService

NewsService --> INewsRepository

ImportService --> INewsSourceRepository
ImportService --> INewsRepository
ImportService --> INewsFetchStrategyFactory
ImportService --> NewsImportSubject
ImportService --> INewsFetchStrategy

%% =========================
%% API
%% =========================

class NewsController {
  GetAll()
  GetById()
  Search()
}

class ImportController {
  Import()
  ImportAll()
}

NewsController --> INewsService
ImportController --> IImportService
```
