import { QuestionUpdate } from "./QuestionUpdate.type";

export interface CurrUserAnswer{
    id:number;
    // questionId:number;
    // userId:number;
    question:QuestionUpdate;
    content:string;
}