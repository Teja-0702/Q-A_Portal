import { Answer } from "./Answer.type";
import { User } from "./User.type";

export interface QuestionWithAnswer {
    id: number;
    content:string;
    isOpen:boolean
    user:User;
    answers:Answer[];
}