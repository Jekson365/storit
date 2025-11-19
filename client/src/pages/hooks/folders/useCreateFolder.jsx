import { useState } from "react"
import API from "../../../Axios"

export const useCreateFolder = () => {
    const [result,setResult] = useState(null)
    const createFolder = async (params) => {
        try {
            const res = await API.post("/folder",params)
            setResult(res)
            return res;
        }catch(err) {
            throw err
        }
    }

    return {createFolder,result,setResult}
}