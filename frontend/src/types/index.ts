export interface User {
  id: string;
  email: string;
  name: string;
  avatarUrl?: string | null;
  role: string;
}

export interface AuthResponse {
  token: string;
  userId: string;
  email: string;
  name: string;
  avatarUrl?: string | null;
  role: string;
}

export interface WhitelistEntry {
  id: string;
  email: string;
  description?: string | null;
  createdAt: string;
  createdBy: string;
}

export type WorkType = 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 | 11;
export const WorkTypeLabels: Record<WorkType, string> = {
  1: 'Novel',
  2: 'Web Novel',
  3: 'Manhwa',
  4: 'Manhua',
  5: 'Manga',
  6: 'Anime',
  7: 'Donghua',
  8: 'Live Action',
  9: 'Dorama',
  10: 'Série',
  11: 'Filme',
};

export type Language = 1 | 2 | 3 | 4 | 5 | 6 | 7;
export const LanguageLabels: Record<Language, string> = {
  1: 'Português',
  2: 'Inglês',
  3: 'Coreano',
  4: 'Japonês',
  5: 'Chinês',
  6: 'Espanhol',
  7: 'Outro',
};

export type ReadingStatus = 1 | 2 | 3 | 4 | 5;
export const ReadingStatusLabels: Record<ReadingStatus, string> = {
  1: 'Lendo',
  2: 'Concluído',
  3: 'Pausado',
  4: 'Planejo Ler',
  5: 'Abandonado',
};

export type CharacterType = 1 | 2 | 3 | 4;
export const CharacterTypeLabels: Record<CharacterType, string> = {
  1: 'Protagonista',
  2: 'Antagonista',
  3: 'Coadjuvante',
  4: 'Extra',
};

export interface WorkChapter {
  volume: number | null;
  chapter: number;
}

export interface WorkFormat {
  id?: string;
  workId?: string;
  workType: WorkType;
  totalChapter: WorkChapter;
  translatedUpTo?: WorkChapter | null;
  isFullyTranslated?: boolean | null;
  translatedLanguage?: Language | null;
  linkWhereToRead?: string | null;
}

export interface Work {
  id: string;
  title: string;
  description: string | null;
  aggregatorLink: string;
  coverImageUrl: string | null;
  originalLanguage: Language;
  formats: WorkFormat[];
  genres?: Genre[];
  alternativeTitles: string[];
}

export interface CreateWorkRequest {
  title: string;
  description?: string | null;
  aggregatorLink: string;
  coverImageUrl?: string | null;
  originalLanguage: Language;
  formats: WorkFormat[];
  genreIds?: string[];
  alternativeTitles?: string[];
}

export interface UpdateWorkRequest {
  title: string;
  description?: string | null;
  aggregatorLink: string;
  coverImageUrl?: string | null;
  formats: WorkFormat[];
  genreIds?: string[];
  alternativeTitles?: string[];
}

export interface Progress {
  id: string;
  workId: string;
  workType: WorkType;
  stoppedAtChapter: WorkChapter;
  readingStatus: ReadingStatus;
  readingDescription: string | null;
  chapterLink?: string | null;
  stoppedAt: string;
}

export interface CreateProgressRequest {
  workId: string;
  workType: WorkType;
  stoppedAtChapter: WorkChapter;
  readingStatus: ReadingStatus;
  readingDescription?: string | null;
  chapterLink?: string | null;
}

export interface BulkUpdateProgressVolumeRequest {
  workType: WorkType;
  startChapter: number;
  endChapter: number;
  volume: number | null;
}

export interface BulkUpdateProgressVolumeResponse {
  updatedCount: number;
}

export interface CharacterAppearance {
  workType: WorkType;
  chapter: WorkChapter;
}

export interface Character {
  id: string;
  workId: string;
  name: string;
  description: string | null;
  imageUrl: string | null;
  characterType: CharacterType;
  firstAppearances: CharacterAppearance[];
  alternativeNames: string[];
  affiliations: string[];
}

export interface CreateCharacterRequest {
  workId: string;
  name: string;
  description?: string | null;
  imageUrl?: string | null;
  characterType: CharacterType;
  firstAppearances: CharacterAppearance[];
  alternativeNames?: string[];
  affiliations?: string[];
}

export interface UpdateCharacterRequest {
  name: string;
  description?: string | null;
  imageUrl?: string | null;
  characterType: CharacterType;
  firstAppearances: CharacterAppearance[];
  alternativeNames?: string[];
  affiliations?: string[];
}

export interface Genre {
  id: string;
  name: string;
  description: string | null;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}

export interface Attachment {
  id: string;
  workId: string;
  title: string;
  category: string;
  content: string | null;
  imageUrl: string | null;
  createdAt: string;
  updatedAt: string | null;
}

export interface CreateAttachmentRequest {
  title: string;
  category: string;
  content?: string | null;
  imageUrl?: string | null;
}

export interface UpdateAttachmentRequest {
  title: string;
  category: string;
  content?: string | null;
  imageUrl?: string | null;
}
