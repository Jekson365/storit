import { useState } from "react";
import API from "../../../Axios";

export const useCreateImage = () => {
    const [result,setResult] = useState({})
    const [loading,setLoading] = useState(false)
    const createImage = async (folderId,File) => {
        const formData = new FormData();
        formData.append("folder_id",folderId)
        File.forEach(file => formData.append("files", file));
        try {
            const res = await API.post("/image",formData,{headers: {
                "Content-Type":"multipart/form-data"
            }})
            setLoading(false)
            setResult(res)
            return res;
        }catch(err) {
            setLoading(false)
            throw err;
            
        }
    }
    return {createImage,result,loading}
}