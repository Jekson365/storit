import API from "../../../Axios"

export const useVerificaiton = () => {
    const verify = async (params) => {
        try {
            const result = await API.post("/verify",params)
            return result.data;
        }catch(err) {
            throw err
        }
    }

    return {verify}
}